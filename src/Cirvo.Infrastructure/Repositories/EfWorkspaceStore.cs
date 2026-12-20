using System.Data;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Domain.Workspaces.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Cirvo.Infrastructure.Repositories;

internal sealed class EfWorkspaceStore(
    AppDbContext db,
    ITenantContext tenantContext,
    ITenantContextAccessor tenantAccessor) : IWorkspaceStore
{
    public Task<Organization?> GetCurrentOrganizationAsync(CancellationToken cancellationToken = default)
    {
        var orgId = new OrganizationId(tenantContext.RequireTenantId().Value);
        return db.Set<Organization>().AsNoTracking().FirstOrDefaultAsync(o => o.Id == orgId, cancellationToken);
    }

    public Task<OrganizationPolicy?> GetOrganizationPolicyAsync(CancellationToken cancellationToken = default) =>
        db.Set<OrganizationPolicy>().AsNoTracking().FirstOrDefaultAsync(cancellationToken);

    public Task<OrganizationMember?> GetMemberByUserIdAsync(UserId userId, CancellationToken cancellationToken = default) =>
        db.Set<OrganizationMember>().AsNoTracking().FirstOrDefaultAsync(m => m.UserId == userId && m.Status != MembershipStatus.Removed, cancellationToken);

    public async Task<IReadOnlyList<Workspace>> ListWorkspacesAsync(CancellationToken cancellationToken = default) =>
        await db.Set<Workspace>().AsNoTracking().ToListAsync(cancellationToken);

    public Task<Workspace?> FindWorkspaceByIdAsync(WorkspaceId id, CancellationToken cancellationToken = default) =>
        db.Set<Workspace>().FirstOrDefaultAsync(w => w.Id == id && w.ArchivedAt == null, cancellationToken);

    public void AddWorkspace(Workspace workspace) => db.Set<Workspace>().Add(workspace);

    public async Task<IReadOnlyList<Room>> ListRoomsAsync(WorkspaceId workspaceId, CancellationToken cancellationToken = default) =>
        await db.Set<Room>().AsNoTracking().Include(r => r.AccessRule).Where(r => r.WorkspaceId == workspaceId).ToListAsync(cancellationToken);

    public Task<Room?> FindRoomByIdAsync(WorkspaceId workspaceId, RoomId roomId, CancellationToken cancellationToken = default) =>
        db.Set<Room>().Include(r => r.AccessRule).FirstOrDefaultAsync(r => r.WorkspaceId == workspaceId && r.Id == roomId && r.ArchivedAt == null, cancellationToken);

    public Task<Room?> FindRoomAsync(RoomId roomId, CancellationToken cancellationToken = default) =>
        db.Set<Room>().Include(r => r.AccessRule).FirstOrDefaultAsync(r => r.Id == roomId && r.ArchivedAt == null, cancellationToken);

    public void AddRoom(Room room) => db.Set<Room>().Add(room);

    public void AddRoomAccessRule(RoomAccessRule rule) => db.Set<RoomAccessRule>().Add(rule);

    public async Task<int> GetNextMapVersionNumberAsync(WorkspaceId workspaceId, CancellationToken cancellationToken = default)
    {
        var max = await db.Set<MapVersion>()
            .AsNoTracking()
            .Where(m => m.WorkspaceId == workspaceId)
            .MaxAsync(m => (int?)m.VersionNumber, cancellationToken);
        return (max ?? 0) + 1;
    }

    public Task<MapVersion?> FindMapVersionByIdAsync(WorkspaceId workspaceId, MapVersionId mapVersionId, CancellationToken cancellationToken = default) =>
        db.Set<MapVersion>().FirstOrDefaultAsync(m => m.WorkspaceId == workspaceId && m.Id == mapVersionId, cancellationToken);

    public void AddMapVersion(MapVersion mapVersion) => db.Set<MapVersion>().Add(mapVersion);

    public async Task<IReadOnlyList<AccessLink>> ListAccessLinksAsync(MemberId? createdByFilter, CancellationToken cancellationToken = default)
    {
        var query = db.Set<AccessLink>().AsNoTracking();
        if (createdByFilter is { } creator)
        {
            query = query.Where(l => l.CreatedByMemberId == creator);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public Task<AccessLink?> FindAccessLinkByIdAsync(AccessLinkId id, CancellationToken cancellationToken = default) =>
        db.Set<AccessLink>().FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

    public void AddAccessLink(AccessLink link) => db.Set<AccessLink>().Add(link);

    public async Task<ResolvedAccessLink?> LookupAccessLinkByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
    {
        var conn = db.Database.GetDbConnection();
        var close = conn.State != ConnectionState.Open;
        if (close)
        {
            await conn.OpenAsync(cancellationToken);
        }

        try
        {
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = """
                SELECT tenant_id, link_id, link_type, workspace_id, room_id, expires_at, max_uses, use_count,
                       host_approval_required, allow_microphone, allow_camera, allow_screen_share, allow_chat,
                       bound_user_id, used_at, revoked_at
                FROM app.get_access_link_by_token_hash(@h)
                LIMIT 1;
                """;
            cmd.Parameters.Add(new NpgsqlParameter("h", tokenHash));
            await using var r = await cmd.ExecuteReaderAsync(cancellationToken);
            if (!await r.ReadAsync(cancellationToken))
            {
                return null;
            }

            var type = Enum.Parse<AccessLinkType>(r.GetString(2), ignoreCase: true);
            return new ResolvedAccessLink(
                new OrganizationId(r.GetGuid(0)),
                new AccessLinkId(r.GetGuid(1)),
                type,
                r.IsDBNull(3) ? null : new WorkspaceId(r.GetGuid(3)),
                r.IsDBNull(4) ? null : new RoomId(r.GetGuid(4)),
                r.GetFieldValue<DateTimeOffset>(5),
                r.IsDBNull(6) ? null : r.GetInt32(6),
                r.GetInt32(7),
                r.GetBoolean(8),
                r.GetBoolean(9),
                r.GetBoolean(10),
                r.GetBoolean(11),
                r.GetBoolean(12),
                r.IsDBNull(13) ? null : new UserId(r.GetGuid(13)),
                r.IsDBNull(14) ? null : r.GetFieldValue<DateTimeOffset>(14),
                r.IsDBNull(15) ? null : r.GetFieldValue<DateTimeOffset>(15));
        }
        finally
        {
            if (close)
            {
                await conn.CloseAsync();
            }
        }
    }

    public async Task<bool> TryConsumeAccessLinkAtomicallyAsync(OrganizationId organizationId, AccessLinkId linkId, DateTimeOffset now, CancellationToken cancellationToken = default)
    {
        var conn = db.Database.GetDbConnection();
        var close = conn.State != ConnectionState.Open;
        if (close)
        {
            await conn.OpenAsync(cancellationToken);
        }

        try
        {
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT app.consume_access_link_atomically(@t, @l, @now);";
            cmd.Parameters.Add(new NpgsqlParameter("t", organizationId.Value));
            cmd.Parameters.Add(new NpgsqlParameter("l", linkId.Value));
            cmd.Parameters.Add(new NpgsqlParameter("now", now));
            var result = await cmd.ExecuteScalarAsync(cancellationToken);
            return result is bool ok && ok;
        }
        finally
        {
            if (close)
            {
                await conn.CloseAsync();
            }
        }
    }

    public async Task<GuestRedemptionRecord> AdmitGuestThroughLinkAsync(
        ResolvedAccessLink link,
        string displayName,
        string? ipAddress,
        string? userAgent,
        DateTimeOffset now,
        CancellationToken cancellationToken = default)
    {
        var prev = tenantContext.TenantId;
        tenantAccessor.Set(link.OrganizationId.ToTenantId());
        try
        {
            await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);

            var guest = GuestIdentity.Admit(link.LinkId, displayName, link.ExpiresAt);
            db.Set<GuestIdentity>().Add(guest);

            GuestJoinRequest? joinRequest = null;
            if (link.HostApprovalRequired)
            {
                joinRequest = GuestJoinRequest.Request(link.LinkId, guest.Id, link.RoomId, now);
                db.Set<GuestJoinRequest>().Add(joinRequest);
            }

            var outcome = link.HostApprovalRequired ? AccessLinkOutcome.AwaitingApproval : AccessLinkOutcome.Admitted;
            db.Set<AccessLinkUsage>().Add(AccessLinkUsage.Record(link.LinkId, outcome, ipAddress, userAgent, now));

            await db.SaveChangesAsync(cancellationToken);
            await tx.CommitAsync(cancellationToken);

            return new GuestRedemptionRecord(guest.Id, joinRequest?.Id, link.HostApprovalRequired, guest.ExpiresAt);
        }
        finally
        {
            if (prev is { } p)
            {
                tenantAccessor.Set(p);
            }
            else
            {
                tenantAccessor.Clear();
            }
        }
    }

    public async Task RecordLinkUsageAsync(
        OrganizationId organizationId,
        AccessLinkId linkId,
        AccessLinkOutcome outcome,
        UserId? userId,
        string? ipAddress,
        string? userAgent,
        DateTimeOffset now,
        CancellationToken cancellationToken = default)
    {
        var prev = tenantContext.TenantId;
        tenantAccessor.Set(organizationId.ToTenantId());
        try
        {
            await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);
            db.Set<AccessLinkUsage>().Add(AccessLinkUsage.Record(linkId, outcome, ipAddress, userAgent, now));
            await db.SaveChangesAsync(cancellationToken);
            await tx.CommitAsync(cancellationToken);
        }
        finally
        {
            if (prev is { } p)
            {
                tenantAccessor.Set(p);
            }
            else
            {
                tenantAccessor.Clear();
            }
        }
    }

    public async Task<IReadOnlyList<GuestJoinRequest>> ListPendingGuestRequestsAsync(CancellationToken cancellationToken = default) =>
        await db.Set<GuestJoinRequest>()
            .AsNoTracking()
            .Where(r => r.Status == GuestJoinStatus.Requested)
            .OrderByDescending(r => r.RequestedAt)
            .ToListAsync(cancellationToken);

    public Task<GuestJoinRequest?> FindGuestJoinRequestByIdAsync(GuestJoinRequestId id, CancellationToken cancellationToken = default) =>
        db.Set<GuestJoinRequest>().FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<long> AddGuestMinutesAsync(DateOnly periodMonth, long minutes, CancellationToken cancellationToken = default)
    {
        var usage = await db.Set<GuestMinuteUsage>().FirstOrDefaultAsync(u => u.PeriodMonth == periodMonth, cancellationToken);
        if (usage is null)
        {
            usage = GuestMinuteUsage.Open(periodMonth);
            db.Set<GuestMinuteUsage>().Add(usage);
        }

        usage.AddMinutes(minutes);
        await db.SaveChangesAsync(cancellationToken);
        return usage.Minutes;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
