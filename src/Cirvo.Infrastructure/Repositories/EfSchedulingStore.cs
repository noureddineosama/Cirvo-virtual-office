using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Scheduling.Entities;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Cirvo.Infrastructure.Repositories;

public sealed class EfSchedulingStore(AppDbContext db, ITenantContext tenant) : ISchedulingStore
{
    public async Task<Organization?> GetCurrentOrganizationAsync(CancellationToken cancellationToken = default)
    {
        if (tenant.TenantId is not { } tid)
        {
            return null;
        }

        var orgId = new OrganizationId(tid.Value);
        return await db.Set<Organization>()
            .FirstOrDefaultAsync(o => o.Id == orgId, cancellationToken);
    }

    public Task<AttendancePolicy?> GetLatestAttendancePolicyAsync(CancellationToken cancellationToken = default) =>
        db.Set<AttendancePolicy>()
            .OrderByDescending(p => p.Version)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<OrganizationMember?> GetMemberByUserIdAsync(UserId userId, CancellationToken cancellationToken = default) =>
        db.Set<OrganizationMember>().FirstOrDefaultAsync(m => m.UserId == userId, cancellationToken);

    public async Task<IReadOnlyList<TeamId>> GetMemberTeamIdsAsync(MemberId memberId, CancellationToken cancellationToken = default) =>
        await db.Set<TeamMember>()
            .Where(tm => tm.MemberId == memberId)
            .Select(tm => tm.TeamId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<TeamId>> GetMentorTeamIdsAsync(MemberId mentorMemberId, CancellationToken cancellationToken = default) =>
        await db.Set<MentorAssignment>()
            .Where(ma => ma.MentorMemberId == mentorMemberId)
            .Select(ma => ma.TeamId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ScheduleRule>> ListRulesAsync(CancellationToken cancellationToken = default) =>
        await db.Set<ScheduleRule>()
            .Include(r => r.Versions)
            .Include(r => r.Members)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task<ScheduleRule?> FindRuleByIdAsync(ScheduleRuleId id, CancellationToken cancellationToken = default) =>
        db.Set<ScheduleRule>()
            .Include(r => r.Versions)
            .Include(r => r.Members)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<IReadOnlyList<ScheduleRuleVersion>> ListRuleVersionsAsync(ScheduleRuleId ruleId, CancellationToken cancellationToken = default) =>
        await db.Set<ScheduleRuleVersion>()
            .Where(v => v.RuleId == ruleId)
            .OrderByDescending(v => v.VersionNumber)
            .ToListAsync(cancellationToken);

    public void AddRule(ScheduleRule rule) => db.Set<ScheduleRule>().Add(rule);

    public void AddRuleVersion(ScheduleRuleVersion version) => db.Set<ScheduleRuleVersion>().Add(version);

    public void AddRuleMember(ScheduleRuleMember ruleMember) => db.Set<ScheduleRuleMember>().Add(ruleMember);

    public async Task<IReadOnlyList<ScheduledSession>> ListSessionsAsync(
        DateTimeOffset? fromUtc,
        DateTimeOffset? toUtc,
        TeamId? teamId,
        bool includeOptional,
        CancellationToken cancellationToken = default)
    {
        var query = db.Set<ScheduledSession>().AsQueryable();

        if (fromUtc is { } from)
        {
            query = query.Where(s => s.EndsAtUtc >= from);
        }

        if (toUtc is { } to)
        {
            query = query.Where(s => s.StartsAtUtc <= to);
        }

        if (teamId is { } tid)
        {
            query = query.Where(s => s.TeamId == tid);
        }

        if (!includeOptional)
        {
            query = query.Where(s => s.CountsTowardAttendance);
        }

        return await query.OrderBy(s => s.StartsAtUtc).ToListAsync(cancellationToken);
    }

    public Task<ScheduledSession?> FindSessionByIdAsync(ScheduledSessionId id, CancellationToken cancellationToken = default) =>
        db.Set<ScheduledSession>()
            .Include(s => s.Notes)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public Task<bool> SessionExistsForRuleAtAsync(ScheduleRuleId ruleId, DateTimeOffset startsAtUtc, CancellationToken cancellationToken = default) =>
        db.Set<ScheduledSession>()
            .AnyAsync(s => s.RuleId == ruleId && s.StartsAtUtc == startsAtUtc, cancellationToken);

    public async Task<IReadOnlyList<ScheduledSession>> FindOverlappingSessionsAsync(
        DateTimeOffset startsAtUtc,
        DateTimeOffset endsAtUtc,
        TeamId? teamId,
        RoomId? roomId,
        ScheduledSessionId? excludeSessionId = null,
        CancellationToken cancellationToken = default)
    {
        var query = db.Set<ScheduledSession>()
            .Where(s => s.Status != SessionStatus.Cancelled && s.StartsAtUtc < endsAtUtc && s.EndsAtUtc > startsAtUtc);

        if (excludeSessionId is { } ex)
        {
            query = query.Where(s => s.Id != ex);
        }

        if (teamId is { } tid && roomId is { } rid)
        {
            query = query.Where(s => s.TeamId == tid || s.RoomId == rid);
        }
        else if (teamId is { } onlyTeam)
        {
            query = query.Where(s => s.TeamId == onlyTeam);
        }
        else if (roomId is { } onlyRoom)
        {
            query = query.Where(s => s.RoomId == onlyRoom);
        }

        return await query.OrderBy(s => s.StartsAtUtc).ToListAsync(cancellationToken);
    }

    public void AddSession(ScheduledSession session) => db.Set<ScheduledSession>().Add(session);

    public async Task<IReadOnlyList<SessionNote>> ListSessionNotesAsync(ScheduledSessionId sessionId, CancellationToken cancellationToken = default) =>
        await db.Set<SessionNote>()
            .Where(n => n.SessionId == sessionId)
            .OrderBy(n => n.CreatedAt)
            .ToListAsync(cancellationToken);

    public void AddSessionNote(SessionNote note) => db.Set<SessionNote>().Add(note);

    public async Task<IReadOnlyList<Holiday>> ListHolidaysAsync(DateOnly? fromDate, DateOnly? toDate, CancellationToken cancellationToken = default)
    {
        var query = db.Set<Holiday>().AsQueryable();
        if (fromDate is { } from)
        {
            query = query.Where(h => h.Date >= from);
        }

        if (toDate is { } to)
        {
            query = query.Where(h => h.Date <= to);
        }

        return await query.OrderBy(h => h.Date).ToListAsync(cancellationToken);
    }

    public Task<Holiday?> FindHolidayByIdAsync(HolidayId id, CancellationToken cancellationToken = default) =>
        db.Set<Holiday>().FirstOrDefaultAsync(h => h.Id == id, cancellationToken);

    public void AddHoliday(Holiday holiday) => db.Set<Holiday>().Add(holiday);

    public void RemoveHoliday(Holiday holiday) => db.Set<Holiday>().Remove(holiday);

    public async Task<IReadOnlyList<Absence>> ListAbsencesAsync(MemberId? memberId, AbsenceStatus? status, CancellationToken cancellationToken = default)
    {
        var query = db.Set<Absence>().AsQueryable();
        if (memberId is { } mid)
        {
            query = query.Where(a => a.MemberId == mid);
        }

        if (status is { } st)
        {
            query = query.Where(a => a.Status == st);
        }

        return await query.OrderByDescending(a => a.FromDate).ToListAsync(cancellationToken);
    }

    public Task<Absence?> FindAbsenceByIdAsync(AbsenceId id, CancellationToken cancellationToken = default) =>
        db.Set<Absence>().FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

    public void AddAbsence(Absence absence) => db.Set<Absence>().Add(absence);

    public async Task<IReadOnlyList<UserId>> GetAffectedUserIdsAsync(TeamId? teamId, CancellationToken cancellationToken = default)
    {
        if (teamId is { } tid)
        {
            var memberIds = await db.Set<TeamMember>()
                .Where(tm => tm.TeamId == tid)
                .Select(tm => tm.MemberId)
                .ToListAsync(cancellationToken);

            var mentorIds = await db.Set<MentorAssignment>()
                .Where(ma => ma.TeamId == tid)
                .Select(ma => ma.MentorMemberId)
                .ToListAsync(cancellationToken);

            var allIds = memberIds.Concat(mentorIds).Distinct().ToList();
            return await db.Set<OrganizationMember>()
                .Where(m => allIds.Contains(m.Id) && m.Status == MembershipStatus.Active)
                .Select(m => m.UserId)
                .ToListAsync(cancellationToken);
        }

        return await db.Set<OrganizationMember>()
            .Where(m => m.Status == MembershipStatus.Active)
            .Select(m => m.UserId)
            .ToListAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
