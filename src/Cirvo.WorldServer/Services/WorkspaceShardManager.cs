using System.Collections.Concurrent;
using System.Security.Cryptography;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Realtime;
using Cirvo.WorldServer.Contracts;

namespace Cirvo.WorldServer.Services;

/// <summary>
/// Authoritative per-workspace shard state manager. Enforces tenant-scoped group isolation
/// (<c>t:{tenantId}:w:{workspaceId}</c>), 2D grid movement validation, per-connection flood throttling,
/// resume-token reconnects, and proximity neighbor discovery.
/// </summary>
public sealed class WorkspaceShardManager(TimeProvider clock)
{
    private const int MaxMovesPerSecond = 15;

    private readonly ConcurrentDictionary<string, WorkspaceShard> _shards = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, ConnectionSession> _connections = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, ResumeRecord> _resumeTokens = new(StringComparer.Ordinal);

    public static string GroupName(Guid tenantId, Guid workspaceId) => $"t:{tenantId:N}:w:{workspaceId:N}";

    public void ConfigureMap(Guid tenantId, Guid workspaceId, GridMapSpec map)
    {
        var shard = GetOrCreateShard(tenantId, workspaceId);
        shard.SetMap(map);
    }

    public ConnectionSession RegisterConnection(string connectionId, RealtimeTicketPayload ticket)
    {
        var session = new ConnectionSession(connectionId, ticket, clock.GetUtcNow());
        _connections[connectionId] = session;
        return session;
    }

    public ConnectionSession? GetConnection(string connectionId) =>
        _connections.TryGetValue(connectionId, out var session) ? session : null;

    public WorkspaceSnapshotDto Join(ConnectionSession session, string? resumeToken, out bool wasResumed)
    {
        var shard = GetOrCreateShard(session.TenantId, session.WorkspaceId);
        var now = clock.GetUtcNow();
        var initialPos = new GridPosition(0, 0);
        Guid? initialRoom = null;
        var initialFacing = "down";
        var initialPresence = "Online";
        var onBreak = false;
        wasResumed = false;

        if (!string.IsNullOrWhiteSpace(resumeToken)
            && _resumeTokens.TryRemove(resumeToken, out var resume)
            && resume.TenantId == session.TenantId
            && resume.WorkspaceId == session.WorkspaceId
            && resume.ParticipantId == session.ParticipantId
            && resume.ExpiresAt > now)
        {
            initialPos = resume.Position;
            initialRoom = resume.RoomId;
            initialFacing = resume.Facing;
            initialPresence = resume.PresenceState;
            onBreak = resume.OnBreak;
            wasResumed = true;
        }

        var newResumeToken = GenerateResumeToken();
        session.CurrentResumeToken = newResumeToken;

        var participant = new ShardParticipant(
            session.ParticipantId,
            session.ConnectionId,
            session.Ticket.DisplayName,
            session.Ticket.RoleCode,
            session.Ticket.IsGuest,
            initialPos,
            initialFacing,
            initialRoom,
            initialPresence,
            onBreak,
            now);

        shard.UpsertParticipant(participant);
        return shard.BuildSnapshot(newResumeToken);
    }

    public MoveOutcome ApplyMove(ConnectionSession session, MoveIntentDto intent)
    {
        var shard = GetOrCreateShard(session.TenantId, session.WorkspaceId);
        var now = clock.GetUtcNow();

        // Flood throttling: reject abusive high-frequency move bursts.
        if (!session.TryConsumeMoveToken(now, MaxMovesPerSecond))
        {
            return MoveOutcome.Throttled();
        }

        var participant = shard.GetParticipant(session.ParticipantId);
        if (participant is null)
        {
            return MoveOutcome.Rejected("not_joined");
        }

        var elapsed = now - participant.LastMoveAt;
        var validation = MovementValidator.Validate(
            shard.Map,
            participant.Position,
            new MoveIntent(intent.TargetX, intent.TargetY, intent.Facing),
            elapsed,
            session.AllowedRestrictedRooms);

        if (!validation.IsAccepted)
        {
            return MoveOutcome.Rejected(validation.RejectionReason ?? "invalid_move", validation.DeniedRoomId);
        }

        participant.Position = validation.Position;
        participant.RoomId = validation.RoomId;
        if (!string.IsNullOrWhiteSpace(intent.Facing))
        {
            participant.Facing = intent.Facing;
        }

        participant.LastMoveAt = now;
        var seq = shard.NextSequence();

        var others = shard.ListParticipants()
            .Where(p => p.ParticipantId != session.ParticipantId)
            .Select(p => (p.ParticipantId, p.Position));
        var nearby = MovementValidator.FindNearbyParticipants(participant.Position, shard.Map.ProximityRadius, others);

        return MoveOutcome.Accepted(
            new WorkspaceSnapshotDto(session.WorkspaceId, seq, session.CurrentResumeToken, [participant.ToDto()]),
            new ProximityChangedDto(session.ParticipantId, nearby));
    }

    public (bool Allowed, string? Reason) TryEnterRoom(ConnectionSession session, Guid roomId)
    {
        var shard = GetOrCreateShard(session.TenantId, session.WorkspaceId);
        var room = shard.Map.Rooms.FirstOrDefault(r => r.RoomId == roomId);
        if (room is { IsRestricted: true } && !session.AllowedRestrictedRooms.Contains(roomId))
        {
            return (false, "room_access_denied");
        }

        var participant = shard.GetParticipant(session.ParticipantId);
        if (participant is not null)
        {
            participant.RoomId = roomId;
        }

        return (true, null);
    }

    public void LeaveRoom(ConnectionSession session, Guid roomId)
    {
        var shard = GetOrCreateShard(session.TenantId, session.WorkspaceId);
        var participant = shard.GetParticipant(session.ParticipantId);
        if (participant is not null && participant.RoomId == roomId)
        {
            participant.RoomId = null;
        }
    }

    public PresenceChangedDto? SetPresence(ConnectionSession session, string state, bool? onBreak = null)
    {
        var shard = GetOrCreateShard(session.TenantId, session.WorkspaceId);
        var participant = shard.GetParticipant(session.ParticipantId);
        if (participant is null)
        {
            return null;
        }

        participant.PresenceState = state;
        if (onBreak is { } br)
        {
            participant.OnBreak = br;
        }

        return new PresenceChangedDto(session.ParticipantId, participant.PresenceState, participant.OnBreak, clock.GetUtcNow());
    }

    public ConnectionSession? Disconnect(string connectionId)
    {
        if (!_connections.TryRemove(connectionId, out var session))
        {
            return null;
        }

        var shard = GetOrCreateShard(session.TenantId, session.WorkspaceId);
        var removed = shard.RemoveParticipant(session.ParticipantId, connectionId);
        if (removed is not null && !string.IsNullOrWhiteSpace(session.CurrentResumeToken))
        {
            _resumeTokens[session.CurrentResumeToken] = new ResumeRecord(
                session.TenantId,
                session.WorkspaceId,
                session.ParticipantId,
                removed.Position,
                removed.RoomId,
                removed.Facing,
                removed.PresenceState,
                removed.OnBreak,
                clock.GetUtcNow().AddMinutes(2));
        }

        return session;
    }

    private WorkspaceShard GetOrCreateShard(Guid tenantId, Guid workspaceId) =>
        _shards.GetOrAdd(GroupName(tenantId, workspaceId), _ => new WorkspaceShard(workspaceId, GridMapSpec.Default()));

    private static string GenerateResumeToken() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(24)).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}

public sealed class ConnectionSession(string connectionId, RealtimeTicketPayload ticket, DateTimeOffset connectedAt)
{
    private readonly Queue<DateTimeOffset> _moveTimestamps = new();
    private readonly object _throttleLock = new();

    public string ConnectionId { get; } = connectionId;

    public RealtimeTicketPayload Ticket { get; } = ticket;

    public Guid TenantId => Ticket.TenantId;

    public Guid WorkspaceId => Ticket.WorkspaceId;

    public Guid ParticipantId => Ticket.ParticipantId;

    public DateTimeOffset ConnectedAt { get; } = connectedAt;

    public string CurrentResumeToken { get; set; } = string.Empty;

    public IReadOnlySet<Guid> AllowedRestrictedRooms { get; } = ticket.AllowedRestrictedRoomIds.ToHashSet();

    public bool TryConsumeMoveToken(DateTimeOffset now, int maxPerSecond)
    {
        lock (_throttleLock)
        {
            var cutoff = now.AddSeconds(-1);
            while (_moveTimestamps.Count > 0 && _moveTimestamps.Peek() < cutoff)
            {
                _moveTimestamps.Dequeue();
            }

            if (_moveTimestamps.Count >= maxPerSecond)
            {
                return false;
            }

            _moveTimestamps.Enqueue(now);
            return true;
        }
    }
}

public sealed record MoveOutcome(
    bool IsAccepted,
    bool IsThrottled,
    string? RejectionReason,
    Guid? DeniedRoomId,
    WorkspaceSnapshotDto? Diff,
    ProximityChangedDto? Proximity)
{
    public static MoveOutcome Accepted(WorkspaceSnapshotDto diff, ProximityChangedDto proximity) =>
        new(true, false, null, null, diff, proximity);

    public static MoveOutcome Rejected(string reason, Guid? deniedRoomId = null) =>
        new(false, false, reason, deniedRoomId, null, null);

    public static MoveOutcome Throttled() =>
        new(false, true, "rate_limit_exceeded", null, null, null);
}

internal sealed class WorkspaceShard(Guid workspaceId, GridMapSpec map)
{
    private readonly ConcurrentDictionary<Guid, ShardParticipant> _participants = new();
    private long _sequence;

    public GridMapSpec Map { get; private set; } = map;

    public void SetMap(GridMapSpec map) => Map = map;

    public long NextSequence() => Interlocked.Increment(ref _sequence);

    public void UpsertParticipant(ShardParticipant participant) => _participants[participant.ParticipantId] = participant;

    public ShardParticipant? GetParticipant(Guid participantId) =>
        _participants.TryGetValue(participantId, out var p) ? p : null;

    public IReadOnlyList<ShardParticipant> ListParticipants() => _participants.Values.ToList();

    public ShardParticipant? RemoveParticipant(Guid participantId, string connectionId)
    {
        if (_participants.TryGetValue(participantId, out var existing) && existing.ConnectionId == connectionId)
        {
            _participants.TryRemove(participantId, out _);
            return existing;
        }

        return null;
    }

    public WorkspaceSnapshotDto BuildSnapshot(string resumeToken) => new(
        workspaceId,
        NextSequence(),
        resumeToken,
        _participants.Values.Select(p => p.ToDto()).ToList());
}

internal sealed class ShardParticipant(
    Guid participantId,
    string connectionId,
    string displayName,
    string roleCode,
    bool isGuest,
    GridPosition position,
    string facing,
    Guid? roomId,
    string presenceState,
    bool onBreak,
    DateTimeOffset lastMoveAt)
{
    public Guid ParticipantId { get; } = participantId;
    public string ConnectionId { get; } = connectionId;
    public string DisplayName { get; } = displayName;
    public string RoleCode { get; } = roleCode;
    public bool IsGuest { get; } = isGuest;
    public GridPosition Position { get; set; } = position;
    public string Facing { get; set; } = facing;
    public Guid? RoomId { get; set; } = roomId;
    public string PresenceState { get; set; } = presenceState;
    public bool OnBreak { get; set; } = onBreak;
    public DateTimeOffset LastMoveAt { get; set; } = lastMoveAt;

    public ParticipantStateDto ToDto() => new(
        ParticipantId, DisplayName, RoleCode, IsGuest, Position.X, Position.Y, Facing, RoomId, PresenceState, OnBreak);
}

internal sealed record ResumeRecord(
    Guid TenantId,
    Guid WorkspaceId,
    Guid ParticipantId,
    GridPosition Position,
    Guid? RoomId,
    string Facing,
    string PresenceState,
    bool OnBreak,
    DateTimeOffset ExpiresAt);
