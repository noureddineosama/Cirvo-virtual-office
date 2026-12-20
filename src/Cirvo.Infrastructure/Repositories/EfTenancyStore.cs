using System.Data;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Audit.Entities;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Results;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Cirvo.Infrastructure.Repositories;

internal sealed class EfTenancyStore(
    AppDbContext db,
    ITenantContext tenantContext,
    ITenantContextAccessor tenantAccessor) : ITenancyStore
{
    public Task<Organization?> GetCurrentOrganizationAsync(CancellationToken cancellationToken = default)
    {
        var orgId = new OrganizationId(tenantContext.RequireTenantId().Value);
        return db.Set<Organization>().FirstOrDefaultAsync(o => o.Id == orgId, cancellationToken);
    }

    public Task<OrganizationPolicy?> GetOrganizationPolicyAsync(CancellationToken cancellationToken = default) =>
        db.Set<OrganizationPolicy>().FirstOrDefaultAsync(cancellationToken);

    public Task<AttendancePolicy?> GetLatestAttendancePolicyAsync(CancellationToken cancellationToken = default) =>
        db.Set<AttendancePolicy>().AsNoTracking().OrderByDescending(p => p.Version).FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyDictionary<string, bool>> GetTenantFeatureFlagsAsync(CancellationToken cancellationToken = default) =>
        await db.Set<TenantFeatureFlag>().AsNoTracking().ToDictionaryAsync(f => f.Key, f => f.Enabled, StringComparer.Ordinal, cancellationToken);

    public Task<OrganizationMember?> GetMemberByUserIdAsync(UserId userId, CancellationToken cancellationToken = default) =>
        db.Set<OrganizationMember>().FirstOrDefaultAsync(m => m.UserId == userId && m.Status != MembershipStatus.Removed, cancellationToken);

    public Task<Role?> FindRoleByIdAsync(RoleId roleId, CancellationToken cancellationToken = default) =>
        db.Set<Role>().AsNoTracking().FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);

    public Task<Role?> FindRoleByCodeAsync(string code, CancellationToken cancellationToken = default) =>
        db.Set<Role>().AsNoTracking().FirstOrDefaultAsync(r => r.Code == code, cancellationToken);

    public async Task<IReadOnlyList<Role>> ListRolesAsync(CancellationToken cancellationToken = default) =>
        await db.Set<Role>().AsNoTracking().ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<(OrganizationMember Member, User User, Role Role)>> ListMembersAsync(
        IReadOnlySet<MemberId>? restrictToMemberIds,
        CancellationToken cancellationToken = default)
    {
        var membersQuery = db.Set<OrganizationMember>().AsNoTracking().Where(m => m.Status != MembershipStatus.Removed);
        if (restrictToMemberIds is not null)
        {
            var ids = restrictToMemberIds.ToList();
            membersQuery = membersQuery.Where(m => ids.Contains(m.Id));
        }

        var rows = await (from m in membersQuery
                          join u in db.Set<User>().AsNoTracking() on m.UserId equals u.Id
                          join r in db.Set<Role>().AsNoTracking() on m.RoleId equals r.Id
                          select new { Member = m, User = u, Role = r })
            .ToListAsync(cancellationToken);

        return rows.Select(x => (x.Member, x.User, x.Role)).ToList();
    }

    public async Task<IReadOnlySet<MemberId>> GetMentorCohortMemberIdsAsync(MemberId mentorMemberId, CancellationToken cancellationToken = default)
    {
        var teamIds = await db.Set<MentorAssignment>()
            .AsNoTracking()
            .Where(a => a.MentorMemberId == mentorMemberId && a.UnassignedAt == null)
            .Select(a => a.TeamId)
            .ToListAsync(cancellationToken);

        var memberIds = await db.Set<TeamMember>()
            .AsNoTracking()
            .Where(tm => teamIds.Contains(tm.TeamId) && tm.LeftAt == null)
            .Select(tm => tm.MemberId)
            .ToListAsync(cancellationToken);

        memberIds.Add(mentorMemberId);
        return memberIds.ToHashSet();
    }

    public Task<OrganizationMember?> FindMemberByIdAsync(MemberId memberId, CancellationToken cancellationToken = default) =>
        db.Set<OrganizationMember>().FirstOrDefaultAsync(m => m.Id == memberId && m.Status != MembershipStatus.Removed, cancellationToken);

    public Task<User?> FindUserByIdAsync(UserId userId, CancellationToken cancellationToken = default) =>
        db.Set<User>().FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

    public Task<User?> FindUserByPhoneAsync(string phoneE164, CancellationToken cancellationToken = default) =>
        db.Set<User>().FirstOrDefaultAsync(u => u.PhoneE164 == phoneE164, cancellationToken);

    public void AddUser(User user) => db.Set<User>().Add(user);

    public void AddMember(OrganizationMember member) => db.Set<OrganizationMember>().Add(member);

    public Task<bool> HasPendingInvitationForPhoneAsync(string phoneE164, CancellationToken cancellationToken = default) =>
        db.Set<Invitation>().AsNoTracking().AnyAsync(i => i.PhoneE164 == phoneE164 && i.Status == InvitationStatus.Pending, cancellationToken);

    public async Task<IReadOnlyList<Invitation>> ListInvitationsAsync(InvitationStatus? status, CancellationToken cancellationToken = default)
    {
        var query = db.Set<Invitation>().AsNoTracking();
        if (status is { } s)
        {
            query = query.Where(i => i.Status == s);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public Task<Invitation?> FindInvitationByIdAsync(InvitationId invitationId, CancellationToken cancellationToken = default) =>
        db.Set<Invitation>().FirstOrDefaultAsync(i => i.Id == invitationId, cancellationToken);

    public void AddInvitationBatch(InvitationBatch batch) => db.Set<InvitationBatch>().Add(batch);

    public void AddInvitation(Invitation invitation) => db.Set<Invitation>().Add(invitation);

    public async Task<InvitationAcceptanceOutcome> AcceptInvitationByTokenHashAsync(
        string tokenHash,
        string fullName,
        string passwordHash,
        string termsVersion,
        string privacyVersion,
        string? ipAddress,
        DateTimeOffset now,
        CancellationToken cancellationToken = default)
    {
        Guid? tenantId = null;
        Guid? invitationId = null;
        string? phoneE164 = null;
        Guid? teamId = null;

        var conn = db.Database.GetDbConnection();
        var close = conn.State != ConnectionState.Open;
        if (close)
        {
            await conn.OpenAsync(cancellationToken);
        }

        try
        {
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT tenant_id, invitation_id, phone_e164, team_id, status, expires_at FROM app.get_invitation_by_token_hash(@h) LIMIT 1;";
            cmd.Parameters.Add(new NpgsqlParameter("h", tokenHash));
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                return new InvitationAcceptanceOutcome(false, ErrorCodes.Invitation.Invalid);
            }

            tenantId = reader.GetGuid(0);
            invitationId = reader.GetGuid(1);
            phoneE164 = reader.GetString(2);
            teamId = reader.IsDBNull(3) ? null : reader.GetGuid(3);
            var status = reader.GetString(4);
            var expiresAt = reader.GetFieldValue<DateTimeOffset>(5);

            if (!string.Equals(status, "Pending", StringComparison.OrdinalIgnoreCase) || expiresAt <= now)
            {
                return new InvitationAcceptanceOutcome(false, ErrorCodes.Invitation.Invalid);
            }
        }
        finally
        {
            if (close)
            {
                await conn.CloseAsync();
            }
        }

        tenantAccessor.Set(new TenantId(tenantId.Value));
        try
        {
            await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);
            var invitation = await db.Set<Invitation>().FirstOrDefaultAsync(i => i.Id == new InvitationId(invitationId.Value), cancellationToken);
            if (invitation is null || !invitation.CanAccept(now))
            {
                return new InvitationAcceptanceOutcome(false, ErrorCodes.Invitation.Invalid);
            }

            var user = await db.Set<User>().FirstOrDefaultAsync(u => u.PhoneE164 == phoneE164, cancellationToken);
            if (user is null)
            {
                user = User.Invite(phoneE164!, fullName);
                db.Set<User>().Add(user);
            }

            user.Activate(passwordHash, now);
            user.AcceptTerms(termsVersion, privacyVersion, now, ipAddress);

            var member = await db.Set<OrganizationMember>().FirstOrDefaultAsync(m => m.UserId == user.Id && m.Status != MembershipStatus.Removed, cancellationToken);
            if (member is null)
            {
                member = OrganizationMember.Add(user.Id, invitation.RoleId, MembershipStatus.Active, invitation.InvitedByMemberId);
                db.Set<OrganizationMember>().Add(member);
            }

            member.Activate(now);

            if (teamId is { } tid)
            {
                var teamIdTyped = new TeamId(tid);
                var alreadyInTeam = await db.Set<TeamMember>().AnyAsync(tm => tm.TeamId == teamIdTyped && tm.MemberId == member.Id && tm.LeftAt == null, cancellationToken);
                if (!alreadyInTeam)
                {
                    db.Set<TeamMember>().Add(TeamMember.Join(teamIdTyped, member.Id, now));
                }
            }

            invitation.Accept(user.Id, now);
            await db.SaveChangesAsync(cancellationToken);
            await tx.CommitAsync(cancellationToken);

            return new InvitationAcceptanceOutcome(true, null, user.Id, new OrganizationId(tenantId.Value));
        }
        finally
        {
            tenantAccessor.Clear();
        }
    }

    public async Task<IReadOnlyList<Team>> ListTeamsAsync(CancellationToken cancellationToken = default) =>
        await db.Set<Team>()
            .AsNoTracking()
            .Include(t => t.Members)
            .Include(t => t.MentorAssignments)
            .ToListAsync(cancellationToken);

    public Task<Team?> FindTeamByIdAsync(TeamId teamId, CancellationToken cancellationToken = default) =>
        db.Set<Team>().FirstOrDefaultAsync(t => t.Id == teamId && t.ArchivedAt == null, cancellationToken);

    public void AddTeam(Team team) => db.Set<Team>().Add(team);

    public void AddTeamMember(TeamMember teamMember) => db.Set<TeamMember>().Add(teamMember);

    public Task<TeamMember?> FindActiveTeamMemberAsync(TeamId teamId, MemberId memberId, CancellationToken cancellationToken = default) =>
        db.Set<TeamMember>().FirstOrDefaultAsync(tm => tm.TeamId == teamId && tm.MemberId == memberId && tm.LeftAt == null, cancellationToken);

    public Task<MentorAssignment?> GetActiveMentorAssignmentAsync(TeamId teamId, CancellationToken cancellationToken = default) =>
        db.Set<MentorAssignment>().FirstOrDefaultAsync(a => a.TeamId == teamId && a.UnassignedAt == null, cancellationToken);

    public void AddMentorAssignment(MentorAssignment assignment) => db.Set<MentorAssignment>().Add(assignment);

    public async Task<IReadOnlyList<AuditLog>> ListAuditLogsAsync(AuditCategory? category, string? action, CancellationToken cancellationToken = default)
    {
        var query = db.Set<AuditLog>().AsNoTracking();
        if (category is { } c)
        {
            query = query.Where(l => l.Category == c);
        }

        if (!string.IsNullOrWhiteSpace(action))
        {
            query = query.Where(l => l.Action == action.Trim());
        }

        return await query.ToListAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
