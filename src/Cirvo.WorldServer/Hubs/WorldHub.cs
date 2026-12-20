using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.WorldServer.Contracts;
using Cirvo.WorldServer.Services;
using Microsoft.AspNetCore.SignalR;

namespace Cirvo.WorldServer.Hubs;

/// <summary>
/// Authoritative World Server SignalR Hub (ADR-004, Roadmap Phase 8).
/// Connections authenticate exclusively via a single-use ticket from <c>POST /api/v1/realtime/ticket</c>,
/// are pinned to their tenant/workspace SignalR group <c>t:{tenantId}:w:{workspaceId}</c>,
/// store presence only in Redis (never attendance), and emit attendance signals to the heartbeat stream.
/// </summary>
public sealed class WorldHub(
    IRealtimeTicketStore ticketStore,
    IPresenceStore presenceStore,
    IHeartbeatStream heartbeatStream,
    WorkspaceShardManager shardManager,
    TimeProvider clock) : Hub<IWorldHubClient>
{
    public override async Task OnConnectedAsync()
    {
        var httpContext = Context.GetHttpContext();
        var ticket = httpContext?.Request.Query["ticket"].FirstOrDefault();

        var payload = !string.IsNullOrWhiteSpace(ticket)
            ? await ticketStore.ConsumeAsync(ticket, Context.ConnectionAborted)
            : null;

        if (payload is null || payload.ExpiresAt <= clock.GetUtcNow())
        {
            await Clients.Caller.Kicked("invalid_or_expired_ticket");
            Context.Abort();
            return;
        }

        shardManager.RegisterConnection(Context.ConnectionId, payload);
        var group = WorkspaceShardManager.GroupName(payload.TenantId, payload.WorkspaceId);
        await Groups.AddToGroupAsync(Context.ConnectionId, group, Context.ConnectionAborted);

        await base.OnConnectedAsync();
    }

    public async Task<WorkspaceSnapshotDto> JoinWorkspace(string? resumeToken = null)
    {
        var session = RequireSession();
        var snapshot = shardManager.Join(session, resumeToken, out var wasResumed);
        var group = WorkspaceShardManager.GroupName(session.TenantId, session.WorkspaceId);

        await presenceStore.SetAsync(
            new TenantId(session.TenantId),
            session.WorkspaceId,
            session.ParticipantId,
            PresenceState.Online,
            Context.ConnectionAborted);

        if (!session.Ticket.IsGuest)
        {
            await heartbeatStream.EnqueueAsync(
                new HeartbeatStreamMessage(
                    new TenantId(session.TenantId),
                    AttendanceEventId.New(),
                    new ScheduledSessionId(session.WorkspaceId),
                    new MemberId(session.ParticipantId),
                    AttendanceEventType.Joined,
                    clock.GetUtcNow(),
                    ClientReportedAt: null,
                    ConnectionId: Context.ConnectionId),
                Context.ConnectionAborted);
        }

        if (wasResumed)
        {
            await Clients.Caller.Reconnected(session.CurrentResumeToken);
        }

        await Clients.Group(group).Snapshot(snapshot);
        return snapshot;
    }

    public async Task Move(MoveIntentDto intent)
    {
        var session = RequireSession();
        var outcome = shardManager.ApplyMove(session, intent);

        if (outcome.IsThrottled)
        {
            throw new HubException("rate_limit_exceeded");
        }

        if (!outcome.IsAccepted)
        {
            if (outcome.DeniedRoomId is { } deniedRoomId)
            {
                await Clients.Caller.AccessDenied(deniedRoomId, outcome.RejectionReason ?? "room_access_denied");
            }

            return;
        }

        var group = WorkspaceShardManager.GroupName(session.TenantId, session.WorkspaceId);
        if (outcome.Diff is not null)
        {
            await Clients.Group(group).Snapshot(outcome.Diff);
        }

        if (outcome.Proximity is not null)
        {
            await Clients.Caller.ProximityChanged(outcome.Proximity);
        }
    }

    public async Task EnterRoom(Guid roomId)
    {
        var session = RequireSession();
        var (allowed, reason) = shardManager.TryEnterRoom(session, roomId);
        if (!allowed)
        {
            await Clients.Caller.AccessDenied(roomId, reason ?? "room_access_denied");
        }
    }

    public Task LeaveRoom(Guid roomId)
    {
        var session = RequireSession();
        shardManager.LeaveRoom(session, roomId);
        return Task.CompletedTask;
    }

    public async Task SetPresence(string state)
    {
        var session = RequireSession();
        if (!Enum.TryParse<PresenceState>(state, ignoreCase: true, out var parsed) || parsed == PresenceState.Offline)
        {
            throw new HubException("invalid_presence_state");
        }

        var updated = shardManager.SetPresence(session, parsed.ToString());
        await presenceStore.SetAsync(
            new TenantId(session.TenantId),
            session.WorkspaceId,
            session.ParticipantId,
            parsed,
            Context.ConnectionAborted);

        if (updated is not null)
        {
            var group = WorkspaceShardManager.GroupName(session.TenantId, session.WorkspaceId);
            await Clients.Group(group).PresenceChanged(updated);
        }
    }

    public async Task StartBreak()
    {
        var session = RequireSession();
        var updated = shardManager.SetPresence(session, PresenceState.Away.ToString(), onBreak: true);
        await presenceStore.SetAsync(
            new TenantId(session.TenantId),
            session.WorkspaceId,
            session.ParticipantId,
            PresenceState.Away,
            Context.ConnectionAborted);

        if (updated is not null)
        {
            var group = WorkspaceShardManager.GroupName(session.TenantId, session.WorkspaceId);
            await Clients.Group(group).PresenceChanged(updated);
        }
    }

    public async Task EndBreak()
    {
        var session = RequireSession();
        var updated = shardManager.SetPresence(session, PresenceState.Online.ToString(), onBreak: false);
        await presenceStore.SetAsync(
            new TenantId(session.TenantId),
            session.WorkspaceId,
            session.ParticipantId,
            PresenceState.Online,
            Context.ConnectionAborted);

        if (updated is not null)
        {
            var group = WorkspaceShardManager.GroupName(session.TenantId, session.WorkspaceId);
            await Clients.Group(group).PresenceChanged(updated);
        }
    }

    public async Task RequestGuestAccess(Guid roomId)
    {
        var session = RequireSession();
        var group = WorkspaceShardManager.GroupName(session.TenantId, session.WorkspaceId);
        var evt = new GuestRequestEventDto(
            Guid.CreateVersion7(),
            roomId,
            session.ParticipantId,
            session.Ticket.DisplayName,
            "Pending");
        await Clients.Group(group).GuestRequestPending(evt);
    }

    public async Task Heartbeat()
    {
        var session = RequireSession();
        if (session.Ticket.IsGuest)
        {
            return;
        }

        await heartbeatStream.EnqueueAsync(
            new HeartbeatStreamMessage(
                new TenantId(session.TenantId),
                AttendanceEventId.New(),
                new ScheduledSessionId(session.WorkspaceId),
                new MemberId(session.ParticipantId),
                AttendanceEventType.Heartbeat,
                clock.GetUtcNow(),
                ClientReportedAt: null,
                ConnectionId: Context.ConnectionId),
            Context.ConnectionAborted);
    }

    public static string ChannelGroupName(Guid tenantId, Guid channelId) => $"t:{tenantId:N}:c:{channelId:N}";

    public Task JoinChannel(Guid channelId)
    {
        var session = RequireSession();
        return Groups.AddToGroupAsync(Context.ConnectionId, ChannelGroupName(session.TenantId, channelId), Context.ConnectionAborted);
    }

    public Task LeaveChannel(Guid channelId)
    {
        var session = RequireSession();
        return Groups.RemoveFromGroupAsync(Context.ConnectionId, ChannelGroupName(session.TenantId, channelId), Context.ConnectionAborted);
    }

    public Task SendChannelMessage(Guid channelId, string body)
    {
        var session = RequireSession();
        if (string.IsNullOrWhiteSpace(body) || body.Length > 4000)
        {
            throw new HubException("invalid_message_body");
        }

        var dto = new ChatMessageDto(channelId, Guid.CreateVersion7(), session.ParticipantId, body.Trim(), clock.GetUtcNow(), null, false);
        return Clients.Group(ChannelGroupName(session.TenantId, channelId)).MessageReceived(dto);
    }

    public Task SendTyping(Guid channelId, bool isTyping)
    {
        var session = RequireSession();
        var dto = new TypingChangedDto(channelId, session.ParticipantId, session.Ticket.DisplayName, isTyping);
        return Clients.OthersInGroup(ChannelGroupName(session.TenantId, channelId)).TypingChanged(dto);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var session = shardManager.Disconnect(Context.ConnectionId);
        if (session is not null)
        {
            await presenceStore.RemoveAsync(new TenantId(session.TenantId), session.WorkspaceId, session.ParticipantId);
            if (!session.Ticket.IsGuest)
            {
                await heartbeatStream.EnqueueAsync(
                    new HeartbeatStreamMessage(
                        new TenantId(session.TenantId),
                        AttendanceEventId.New(),
                        new ScheduledSessionId(session.WorkspaceId),
                        new MemberId(session.ParticipantId),
                        exception is null ? AttendanceEventType.Left : AttendanceEventType.Disconnected,
                        clock.GetUtcNow(),
                        ClientReportedAt: null,
                        ConnectionId: Context.ConnectionId));
            }
        }

        await base.OnDisconnectedAsync(exception);
    }

    private ConnectionSession RequireSession() =>
        shardManager.GetConnection(Context.ConnectionId)
        ?? throw new HubException("unauthenticated_session");
}
