using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Domain.Reporting.Entities;
using Cirvo.Domain.Scheduling.Entities;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Cirvo.Infrastructure.Repositories;

public sealed class EfReportingStore(AppDbContext db, ITenantContext tenant) : IReportingStore
{
    public async Task<Organization?> GetCurrentOrganizationAsync(CancellationToken cancellationToken = default)
    {
        if (tenant.TenantId is not { } tid)
        {
            return null;
        }

        var orgId = new OrganizationId(tid.Value);
        return await db.Set<Organization>().FirstOrDefaultAsync(o => o.Id == orgId, cancellationToken);
    }

    public Task<AttendancePolicy?> GetLatestAttendancePolicyAsync(CancellationToken cancellationToken = default) =>
        db.Set<AttendancePolicy>().OrderByDescending(p => p.Version).FirstOrDefaultAsync(cancellationToken);

    public Task<OrganizationMember?> GetMemberByUserIdAsync(UserId userId, CancellationToken cancellationToken = default) =>
        db.Set<OrganizationMember>().FirstOrDefaultAsync(m => m.UserId == userId, cancellationToken);

    public async Task<IReadOnlyList<TeamId>> GetMentorTeamIdsAsync(MemberId mentorMemberId, CancellationToken cancellationToken = default) =>
        await db.Set<MentorAssignment>()
            .Where(ma => ma.MentorMemberId == mentorMemberId)
            .Select(ma => ma.TeamId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MemberId>> GetMentorCohortMemberIdsAsync(MemberId mentorMemberId, CancellationToken cancellationToken = default)
    {
        var teamIds = await GetMentorTeamIdsAsync(mentorMemberId, cancellationToken);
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

    public async Task<IReadOnlyList<AttendanceReportRow>> QueryAttendanceReportRowsAsync(
        DateTimeOffset? fromUtc,
        DateTimeOffset? toUtc,
        TeamId? teamId,
        IReadOnlyCollection<MemberId>? allowedMemberIds,
        bool includeOptional = false,
        CancellationToken cancellationToken = default)
    {
        var sessionQuery = db.Set<ScheduledSession>().Where(s => s.Status != SessionStatus.Cancelled);
        if (fromUtc is { } from)
        {
            sessionQuery = sessionQuery.Where(s => s.StartsAtUtc >= from);
        }

        if (toUtc is { } to)
        {
            sessionQuery = sessionQuery.Where(s => s.StartsAtUtc <= to);
        }

        if (teamId is { } tid)
        {
            sessionQuery = sessionQuery.Where(s => s.TeamId == tid);
        }

        if (!includeOptional)
        {
            sessionQuery = sessionQuery.Where(s => s.CountsTowardAttendance);
        }

        var sessions = await sessionQuery.ToDictionaryAsync(s => s.Id, cancellationToken);
        if (sessions.Count == 0)
        {
            return [];
        }

        var sessionIds = sessions.Keys.ToList();
        var attendanceQuery = db.Set<AttendanceSession>()
            .Where(a => sessionIds.Contains(a.ScheduledSessionId));

        if (allowedMemberIds is not null)
        {
            var allowedList = allowedMemberIds.ToList();
            attendanceQuery = attendanceQuery.Where(a => allowedList.Contains(a.MemberId));
        }

        var records = await attendanceQuery.ToListAsync(cancellationToken);
        if (records.Count == 0)
        {
            return [];
        }

        var memberIds = records.Select(r => r.MemberId).Distinct().ToList();
        var members = await db.Set<OrganizationMember>()
            .Where(m => memberIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, cancellationToken);

        var userIds = members.Values.Select(m => m.UserId).Distinct().ToList();
        var users = await db.Set<User>()
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, cancellationToken);

        var teams = await db.Set<Team>().ToDictionaryAsync(t => t.Id, cancellationToken);
        var teamMembers = await db.Set<TeamMember>()
            .Where(tm => memberIds.Contains(tm.MemberId))
            .ToListAsync(cancellationToken);
        var memberPrimaryTeam = teamMembers
            .GroupBy(tm => tm.MemberId)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.JoinedAt).First().TeamId);

        var rows = new List<AttendanceReportRow>(records.Count);
        foreach (var r in records)
        {
            if (!sessions.TryGetValue(r.ScheduledSessionId, out var s))
            {
                continue;
            }

            var memberName = members.TryGetValue(r.MemberId, out var m) && users.TryGetValue(m.UserId, out var u)
                ? u.FullName
                : r.MemberId.Value.ToString();

            var effectiveTeamId = s.TeamId ?? (memberPrimaryTeam.TryGetValue(r.MemberId, out var pt) ? pt : (TeamId?)null);
            var teamName = effectiveTeamId is { } et && teams.TryGetValue(et, out var t) ? t.Name : "Unassigned";

            rows.Add(new AttendanceReportRow(
                r.Id.Value,
                s.Id.Value,
                r.MemberId.Value,
                memberName,
                effectiveTeamId?.Value,
                teamName,
                s.StartsAtUtc,
                s.EndsAtUtc,
                r.FirstVerifiedJoinAt,
                (int)Math.Round(r.CountedLatenessSeconds / 60.0),
                (int)Math.Round(r.ConnectedSeconds / 60.0),
                r.DisconnectCount,
                r.Status,
                s.CountsTowardAttendance,
                r.IsFinal));
        }

        return rows.OrderBy(r => r.ScheduledStartUtc).ThenBy(r => r.MemberName, StringComparer.Ordinal).ToList();
    }

    public async Task<IReadOnlyList<TeamAttendanceAggregate>> QueryTeamComparisonAsync(
        DateTimeOffset fromUtc,
        DateTimeOffset toUtc,
        CancellationToken cancellationToken = default)
    {
        var rows = await QueryAttendanceReportRowsAsync(fromUtc, toUtc, null, null, includeOptional: false, cancellationToken);
        var teams = await db.Set<Team>().OrderBy(t => t.Name).ToListAsync(cancellationToken);

        var grouped = rows
            .Where(r => r.TeamId.HasValue)
            .GroupBy(r => r.TeamId!.Value)
            .ToDictionary(g => g.Key, g => g.ToList());

        var result = new List<TeamAttendanceAggregate>(teams.Count);
        foreach (var team in teams)
        {
            grouped.TryGetValue(team.Id.Value, out var list);
            list ??= [];

            var onTime = list.Count(x => x.Status == AttendanceStatus.OnTime);
            var late = list.Count(x => x.Status == AttendanceStatus.Late);
            var partial = list.Count(x => x.Status == AttendanceStatus.PartialAttendance);
            var absent = list.Count(x => x.Status == AttendanceStatus.Absent);
            var excused = list.Count(x => x.Status == AttendanceStatus.Excused);
            var pending = list.Count(x => x.Status == AttendanceStatus.PendingReview);
            var present = onTime + late + partial;
            var connectedSec = list.Sum(x => (long)x.ConnectedMinutes * 60L);

            result.Add(new TeamAttendanceAggregate(
                team.Id.Value,
                team.Name,
                list.Count,
                present,
                onTime,
                late,
                absent,
                excused,
                pending,
                connectedSec));
        }

        return result;
    }

    public async Task<int> CountPresentNowAsync(DateTimeOffset nowUtc, CancellationToken cancellationToken = default)
    {
        var liveSessionIds = await db.Set<ScheduledSession>()
            .Where(s => s.Status == SessionStatus.Live || (s.Status == SessionStatus.Scheduled && s.StartsAtUtc <= nowUtc && s.EndsAtUtc >= nowUtc))
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        if (liveSessionIds.Count == 0)
        {
            return 0;
        }

        return await db.Set<AttendanceSession>()
            .Where(a => liveSessionIds.Contains(a.ScheduledSessionId) && a.FirstVerifiedJoinAt != null && a.LastLeftAt == null)
            .CountAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<DailyAttendanceSummary>> ListDailySummariesAsync(DateOnly fromDate, DateOnly toDate, TeamId? teamId, CancellationToken cancellationToken = default)
    {
        var query = db.Set<DailyAttendanceSummary>().Where(d => d.Date >= fromDate && d.Date <= toDate);
        if (teamId is { } tid)
        {
            query = query.Where(d => d.TeamId == tid);
        }

        return await query.OrderBy(d => d.Date).ToListAsync(cancellationToken);
    }

    public Task<DailyAttendanceSummary?> FindDailySummaryAsync(DateOnly date, TeamId? teamId, CancellationToken cancellationToken = default) =>
        db.Set<DailyAttendanceSummary>().FirstOrDefaultAsync(d => d.Date == date && d.TeamId == teamId, cancellationToken);

    public void AddDailySummary(DailyAttendanceSummary summary) => db.Set<DailyAttendanceSummary>().Add(summary);

    public Task<MemberPeriodSummary?> FindMemberPeriodSummaryAsync(MemberId memberId, SummaryPeriod period, DateOnly periodStart, CancellationToken cancellationToken = default) =>
        db.Set<MemberPeriodSummary>().FirstOrDefaultAsync(m => m.MemberId == memberId && m.Period == period && m.PeriodStart == periodStart, cancellationToken);

    public void AddMemberPeriodSummary(MemberPeriodSummary summary) => db.Set<MemberPeriodSummary>().Add(summary);

    public async Task<IReadOnlyList<ReportSchedule>> ListReportSchedulesAsync(CancellationToken cancellationToken = default) =>
        await db.Set<ReportSchedule>().OrderBy(r => r.CreatedAt).ToListAsync(cancellationToken);

    public Task<ReportSchedule?> FindReportScheduleByIdAsync(ReportScheduleId id, CancellationToken cancellationToken = default) =>
        db.Set<ReportSchedule>().FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public void AddReportSchedule(ReportSchedule schedule) => db.Set<ReportSchedule>().Add(schedule);

    public void RemoveReportSchedule(ReportSchedule schedule) => db.Set<ReportSchedule>().Remove(schedule);

    public async Task<IReadOnlyList<ExportJob>> ListExportJobsAsync(MemberId? requestedByFilter, CancellationToken cancellationToken = default)
    {
        var query = db.Set<ExportJob>().AsQueryable();
        if (requestedByFilter is { } mid)
        {
            query = query.Where(e => e.RequestedByMemberId == mid);
        }

        return await query.OrderByDescending(e => e.CreatedAt).ToListAsync(cancellationToken);
    }

    public Task<ExportJob?> FindExportJobByIdAsync(ExportJobId id, CancellationToken cancellationToken = default) =>
        db.Set<ExportJob>().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public void AddExportJob(ExportJob job) => db.Set<ExportJob>().Add(job);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => db.SaveChangesAsync(cancellationToken);
}
