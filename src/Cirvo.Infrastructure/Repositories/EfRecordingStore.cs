using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Recordings.Entities;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Domain.Workspaces.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Cirvo.Infrastructure.Repositories;

internal sealed class EfRecordingStore(AppDbContext db, ITenantContext tenantContext) : IRecordingStore
{
    public async Task<Organization?> GetCurrentOrganizationAsync(CancellationToken cancellationToken = default)
    {
        if (tenantContext.TenantId is not { } tenantId)
        {
            return null;
        }

        return await db.Set<Organization>()
            .FirstOrDefaultAsync(o => o.Id == new OrganizationId(tenantId.Value), cancellationToken);
    }

    public Task<OrganizationPolicy?> GetOrganizationPolicyAsync(CancellationToken cancellationToken = default) =>
        db.Set<OrganizationPolicy>().FirstOrDefaultAsync(cancellationToken);

    public Task<OrganizationMember?> GetMemberByUserIdAsync(UserId userId, CancellationToken cancellationToken = default) =>
        db.Set<OrganizationMember>()
            .FirstOrDefaultAsync(m => m.UserId == userId && m.Status == MembershipStatus.Active, cancellationToken);

    public async Task<string?> GetMemberRoleCodeAsync(OrganizationMember member, CancellationToken cancellationToken = default) =>
        await db.Set<Role>()
            .Where(r => r.Id == member.RoleId)
            .Select(r => r.Code)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<UserId>> ListOrgAdminUserIdsAsync(CancellationToken cancellationToken = default)
    {
        var adminRoleId = await db.Set<Role>()
            .Where(r => r.Code == "OrganizationAdmin")
            .Select(r => r.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (adminRoleId.Value == Guid.Empty)
        {
            return [];
        }

        return await db.Set<OrganizationMember>()
            .Where(m => m.RoleId == adminRoleId && m.Status == MembershipStatus.Active)
            .Select(m => m.UserId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlySet<TeamId>> GetMemberTeamIdsAsync(MemberId memberId, CancellationToken cancellationToken = default)
    {
        var ids = await db.Set<TeamMember>()
            .Where(tm => tm.MemberId == memberId)
            .Select(tm => tm.TeamId)
            .ToListAsync(cancellationToken);
        return ids.ToHashSet();
    }

    public async Task<IReadOnlySet<TeamId>> GetMentorTeamIdsAsync(MemberId mentorMemberId, CancellationToken cancellationToken = default)
    {
        var ids = await db.Set<MentorAssignment>()
            .Where(ma => ma.MentorMemberId == mentorMemberId)
            .Select(ma => ma.TeamId)
            .ToListAsync(cancellationToken);
        return ids.ToHashSet();
    }

    public async Task<(Room? Room, RoomAccessRule? Rule)> FindRoomWithRuleAsync(RoomId roomId, CancellationToken cancellationToken = default)
    {
        var room = await db.Set<Room>().FirstOrDefaultAsync(r => r.Id == roomId, cancellationToken);
        if (room is null)
        {
            return (null, null);
        }

        var rule = await db.Set<RoomAccessRule>().FirstOrDefaultAsync(r => r.RoomId == roomId, cancellationToken);
        return (room, rule);
    }

    public Task<DriveConnection?> GetDriveConnectionAsync(CancellationToken cancellationToken = default) =>
        db.Set<DriveConnection>().FirstOrDefaultAsync(cancellationToken);

    public Task<Recording?> FindRecordingByIdAsync(RecordingId id, CancellationToken cancellationToken = default) =>
        db.Set<Recording>()
            .Include(r => r.UploadAttempts)
            .Include(r => r.Consents)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public Task<Recording?> FindRecordingByEgressIdAsync(string egressId, CancellationToken cancellationToken = default) =>
        db.Set<Recording>()
            .Include(r => r.UploadAttempts)
            .FirstOrDefaultAsync(r => r.EgressId == egressId, cancellationToken);

    public async Task<IReadOnlyList<Recording>> ListRecordingsAsync(TeamId? teamId, int limit, CancellationToken cancellationToken = default)
    {
        var query = db.Set<Recording>().Include(r => r.Consents).AsQueryable();
        if (teamId is { } tid)
        {
            query = query.Where(r => r.TeamId == tid);
        }

        return await query
            .OrderByDescending(r => r.StartedAt)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public void AddRecording(Recording recording) => db.Set<Recording>().Add(recording);

    public void AddDriveConnection(DriveConnection connection) => db.Set<DriveConnection>().Add(connection);

    public void AddConsent(RecordingConsent consent) => db.Set<RecordingConsent>().Add(consent);

    public void AddAccessLog(RecordingAccessLog log) => db.Set<RecordingAccessLog>().Add(log);

    public void AddUploadAttempt(UploadAttempt attempt) => db.Set<UploadAttempt>().Add(attempt);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => db.SaveChangesAsync(cancellationToken);
}
