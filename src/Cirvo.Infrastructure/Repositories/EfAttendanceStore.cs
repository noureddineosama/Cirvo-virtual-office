using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Scheduling.Entities;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Cirvo.Infrastructure.Repositories;

public sealed class EfAttendanceStore(AppDbContext db) : IAttendanceStore
{
    public Task<OrganizationMember?> GetMemberByUserIdAsync(UserId userId, CancellationToken cancellationToken = default) =>
        db.Set<OrganizationMember>().FirstOrDefaultAsync(m => m.UserId == userId, cancellationToken);

    public Task<OrganizationMember?> GetMemberByIdAsync(MemberId memberId, CancellationToken cancellationToken = default) =>
        db.Set<OrganizationMember>().FirstOrDefaultAsync(m => m.Id == memberId, cancellationToken);

    public async Task<IReadOnlyList<OrganizationMember>> GetExpectedMembersForSessionAsync(ScheduledSession session, CancellationToken cancellationToken = default)
    {
        if (session.TeamId is { } tid)
        {
            var memberIds = await db.Set<TeamMember>()
                .Where(tm => tm.TeamId == tid)
                .Select(tm => tm.MemberId)
                .ToListAsync(cancellationToken);

            return await db.Set<OrganizationMember>()
                .Where(m => memberIds.Contains(m.Id) && m.Status == MembershipStatus.Active)
                .ToListAsync(cancellationToken);
        }

        if (session.RuleId is { } ruleId)
        {
            var ruleMemberIds = await db.Set<ScheduleRuleMember>()
                .Where(rm => rm.RuleId == ruleId)
                .Select(rm => rm.MemberId)
                .ToListAsync(cancellationToken);

            if (ruleMemberIds.Count > 0)
            {
                return await db.Set<OrganizationMember>()
                    .Where(m => ruleMemberIds.Contains(m.Id) && m.Status == MembershipStatus.Active)
                    .ToListAsync(cancellationToken);
            }
        }

        return await db.Set<OrganizationMember>()
            .Where(m => m.Status == MembershipStatus.Active)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MemberId>> GetMentorCohortMemberIdsAsync(MemberId mentorMemberId, CancellationToken cancellationToken = default)
    {
        var teamIds = await db.Set<MentorAssignment>()
            .Where(ma => ma.MentorMemberId == mentorMemberId)
            .Select(ma => ma.TeamId)
            .ToListAsync(cancellationToken);

        if (teamIds.Count == 0)
        {
            return [];
        }

        return await db.Set<TeamMember>()
            .Where(tm => teamIds.Contains(tm.TeamId))
            .Select(tm => tm.MemberId)
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    public async Task<TeamId?> GetPrimaryTeamIdForMemberAsync(MemberId memberId, CancellationToken cancellationToken = default)
    {
        var teamMember = await db.Set<TeamMember>()
            .Where(tm => tm.MemberId == memberId)
            .OrderBy(tm => tm.JoinedAt)
            .FirstOrDefaultAsync(cancellationToken);
        return teamMember?.TeamId;
    }

    public Task<ScheduledSession?> FindScheduledSessionByIdAsync(ScheduledSessionId sessionId, CancellationToken cancellationToken = default) =>
        db.Set<ScheduledSession>().FirstOrDefaultAsync(s => s.Id == sessionId, cancellationToken);

    public Task<bool> HasApprovedAbsenceOnDateAsync(MemberId memberId, DateOnly date, CancellationToken cancellationToken = default) =>
        db.Set<Absence>().AnyAsync(
            a => a.MemberId == memberId && a.Status == AbsenceStatus.Approved && a.FromDate <= date && a.ToDate >= date,
            cancellationToken);

    public Task<bool> EventExistsAsync(AttendanceEventId eventId, CancellationToken cancellationToken = default) =>
        db.Set<AttendanceEvent>().AnyAsync(e => e.Id == eventId, cancellationToken);

    public void AddEvent(AttendanceEvent attendanceEvent) => db.Set<AttendanceEvent>().Add(attendanceEvent);

    public async Task<IReadOnlyList<AttendanceEvent>> ListEventsAsync(ScheduledSessionId sessionId, MemberId memberId, CancellationToken cancellationToken = default) =>
        await db.Set<AttendanceEvent>()
            .Where(e => e.ScheduledSessionId == sessionId && e.MemberId == memberId)
            .OrderBy(e => e.OccurredAt)
            .ToListAsync(cancellationToken);

    public Task<AttendanceSession?> FindAttendanceSessionAsync(ScheduledSessionId sessionId, MemberId memberId, CancellationToken cancellationToken = default) =>
        db.Set<AttendanceSession>()
            .Include(a => a.Intervals)
            .Include(a => a.Adjustments)
            .Include(a => a.CorrectionRequests)
            .FirstOrDefaultAsync(a => a.ScheduledSessionId == sessionId && a.MemberId == memberId, cancellationToken);

    public Task<AttendanceSession?> FindAttendanceSessionByIdAsync(AttendanceSessionId id, CancellationToken cancellationToken = default) =>
        db.Set<AttendanceSession>()
            .Include(a => a.Intervals)
            .Include(a => a.Adjustments)
            .Include(a => a.CorrectionRequests)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

    public async Task<IReadOnlyList<AttendanceSession>> ListAttendanceSessionsAsync(
        ScheduledSessionId? scheduledSessionId,
        MemberId? memberId,
        DateTimeOffset? fromUtc,
        DateTimeOffset? toUtc,
        CancellationToken cancellationToken = default)
    {
        var query = db.Set<AttendanceSession>().AsQueryable();

        if (scheduledSessionId is { } sid)
        {
            query = query.Where(a => a.ScheduledSessionId == sid);
        }

        if (memberId is { } mid)
        {
            query = query.Where(a => a.MemberId == mid);
        }

        if (fromUtc is not null || toUtc is not null)
        {
            var sessionQuery = db.Set<ScheduledSession>().AsQueryable();
            if (fromUtc is { } from)
            {
                sessionQuery = sessionQuery.Where(s => s.StartsAtUtc >= from);
            }

            if (toUtc is { } to)
            {
                sessionQuery = sessionQuery.Where(s => s.StartsAtUtc <= to);
            }

            var sessionIds = await sessionQuery.Select(s => s.Id).ToListAsync(cancellationToken);
            query = query.Where(a => sessionIds.Contains(a.ScheduledSessionId));
        }

        return await query.OrderByDescending(a => a.CreatedAt).ToListAsync(cancellationToken);
    }

    public void AddAttendanceSession(AttendanceSession session) => db.Set<AttendanceSession>().Add(session);

    public async Task ReplaceIntervalsAsync(AttendanceSessionId attendanceSessionId, IReadOnlyList<ConnectionInterval> newIntervals, CancellationToken cancellationToken = default)
    {
        var existing = await db.Set<ConnectionInterval>()
            .Where(i => i.AttendanceSessionId == attendanceSessionId)
            .ToListAsync(cancellationToken);

        if (existing.Count > 0)
        {
            db.Set<ConnectionInterval>().RemoveRange(existing);
        }

        if (newIntervals.Count > 0)
        {
            db.Set<ConnectionInterval>().AddRange(newIntervals);
        }
    }

    public void AddAdjustment(AttendanceAdjustment adjustment) => db.Set<AttendanceAdjustment>().Add(adjustment);

    public async Task<IReadOnlyList<AttendanceAdjustment>> ListAdjustmentsAsync(AttendanceSessionId attendanceSessionId, CancellationToken cancellationToken = default) =>
        await db.Set<AttendanceAdjustment>()
            .Where(a => a.AttendanceSessionId == attendanceSessionId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);

    public void AddCorrectionRequest(CorrectionRequest request) => db.Set<CorrectionRequest>().Add(request);

    public Task<CorrectionRequest?> FindCorrectionRequestByIdAsync(CorrectionRequestId id, CancellationToken cancellationToken = default) =>
        db.Set<CorrectionRequest>().FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<IReadOnlyList<CorrectionRequest>> ListCorrectionRequestsAsync(CorrectionState? state, MemberId? requesterFilter, CancellationToken cancellationToken = default)
    {
        var query = db.Set<CorrectionRequest>().AsQueryable();
        if (state is { } s)
        {
            query = query.Where(c => c.State == s);
        }

        if (requesterFilter is { } r)
        {
            query = query.Where(c => c.RequesterMemberId == r);
        }

        return await query.OrderByDescending(c => c.CreatedAt).ToListAsync(cancellationToken);
    }

    public Task<StudentStanding?> FindStudentStandingAsync(MemberId memberId, StandingPeriod period, DateOnly periodStart, CancellationToken cancellationToken = default) =>
        db.Set<StudentStanding>().FirstOrDefaultAsync(
            s => s.MemberId == memberId && s.Period == period && s.PeriodStart == periodStart,
            cancellationToken);

    public async Task<IReadOnlyList<StudentStanding>> ListStudentStandingsAsync(StandingPeriod? period, MemberId? memberId, CancellationToken cancellationToken = default)
    {
        var query = db.Set<StudentStanding>().AsQueryable();
        if (period is { } p)
        {
            query = query.Where(s => s.Period == p);
        }

        if (memberId is { } mid)
        {
            query = query.Where(s => s.MemberId == mid);
        }

        return await query.OrderByDescending(s => s.ComputedAt).ToListAsync(cancellationToken);
    }

    public void AddStudentStanding(StudentStanding standing) => db.Set<StudentStanding>().Add(standing);

    public async Task<(int TotalRequired, int Attended, bool HasPendingReview)> GetMemberAttendanceStatsAsync(
        MemberId memberId,
        DateTimeOffset fromUtc,
        DateTimeOffset toUtc,
        CancellationToken cancellationToken = default)
    {
        var requiredSessionIds = await db.Set<ScheduledSession>()
            .Where(s => s.CountsTowardAttendance && s.Status != SessionStatus.Cancelled && s.StartsAtUtc >= fromUtc && s.StartsAtUtc <= toUtc)
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        if (requiredSessionIds.Count == 0)
        {
            return (0, 0, false);
        }

        var records = await db.Set<AttendanceSession>()
            .Where(a => a.MemberId == memberId && requiredSessionIds.Contains(a.ScheduledSessionId))
            .ToListAsync(cancellationToken);

        var total = records.Count;
        var attended = records.Count(r => r.Status is AttendanceStatus.OnTime or AttendanceStatus.Late or AttendanceStatus.Excused or AttendanceStatus.PartialAttendance);
        var hasPending = records.Any(r => r.Status == AttendanceStatus.PendingReview);
        return (total, attended, hasPending);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
