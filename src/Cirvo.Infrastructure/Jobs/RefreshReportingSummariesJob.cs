using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Reporting.Entities;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cirvo.Infrastructure.Jobs;

/// <summary>
/// Refreshes <see cref="DailyAttendanceSummary"/> and <see cref="MemberPeriodSummary"/> read models
/// and invalidates tenant-keyed dashboard cache entries.
/// </summary>
public sealed class RefreshReportingSummariesJob(
    IReportingStore reportingStore,
    ITimeZoneConverter tz,
    ITenantContext tenant,
    IQueryCache cache,
    TimeProvider clock,
    ILogger<RefreshReportingSummariesJob> logger)
{
    public async Task<int> ExecuteForCurrentTenantAsync(DateOnly? targetDate = null, CancellationToken cancellationToken = default)
    {
        if (tenant.TenantId is not { } tid)
        {
            return 0;
        }

        var org = await reportingStore.GetCurrentOrganizationAsync(cancellationToken);
        var timeZoneId = org?.TimeZoneId ?? "UTC";
        var now = clock.GetUtcNow();
        var date = targetDate ?? tz.ToLocalDate(now, timeZoneId);

        var (dayStartUtc, dayEndUtc) = tz.ResolveLocalOccurrence(date, TimeOnly.MinValue, new TimeOnly(23, 59, 59), timeZoneId);
        var rows = await reportingStore.QueryAttendanceReportRowsAsync(dayStartUtc, dayEndUtc, null, null, includeOptional: false, cancellationToken);

        // Organization-wide daily summary (TeamId = null)
        await UpsertDailyAsync(date, null, rows, cancellationToken);

        // Per-team daily summaries
        foreach (var byTeam in rows.Where(r => r.TeamId.HasValue).GroupBy(r => new TeamId(r.TeamId!.Value)))
        {
            await UpsertDailyAsync(date, byTeam.Key, byTeam.ToList(), cancellationToken);
        }

        // Refresh monthly MemberPeriodSummary for all members appearing in the current month
        var monthStart = new DateOnly(date.Year, date.Month, 1);
        var monthStartUtc = new DateTimeOffset(monthStart.Year, monthStart.Month, 1, 0, 0, 0, TimeSpan.Zero);
        var monthEndUtc = monthStartUtc.AddMonths(1);
        var monthRows = await reportingStore.QueryAttendanceReportRowsAsync(monthStartUtc, monthEndUtc, null, null, includeOptional: false, cancellationToken);

        foreach (var byMember in monthRows.GroupBy(r => new MemberId(r.MemberId)))
        {
            var list = byMember.ToList();
            var scheduled = list.Count;
            var attended = list.Count(r => r.Status is AttendanceStatus.OnTime or AttendanceStatus.Late or AttendanceStatus.PartialAttendance or AttendanceStatus.Excused);
            var onTime = list.Count(r => r.Status == AttendanceStatus.OnTime);
            var punctuality = attended == 0 ? 100m : Math.Round((decimal)onTime * 100m / attended, 2);
            var avgLateness = list.Count == 0 ? 0m : Math.Round((decimal)list.Average(r => r.CountedLatenessMinutes), 2);
            var scheduledSec = list.Sum(r => (long)(r.ScheduledEndUtc - r.ScheduledStartUtc).TotalSeconds);
            var connectedSec = list.Sum(r => (long)r.ConnectedMinutes * 60L);
            var leftEarly = list.Count(r => r.Status == AttendanceStatus.PartialAttendance);

            var summary = await reportingStore.FindMemberPeriodSummaryAsync(byMember.Key, SummaryPeriod.Month, monthStart, cancellationToken);
            if (summary is null)
            {
                summary = MemberPeriodSummary.Open(byMember.Key, SummaryPeriod.Month, monthStart);
                reportingStore.AddMemberPeriodSummary(summary);
            }

            summary.Update(scheduled, attended, punctuality, avgLateness, scheduledSec, connectedSec, leftEarly);
        }

        await reportingStore.SaveChangesAsync(cancellationToken);

        // Invalidate tenant-keyed dashboard cache.
        await cache.RemoveAsync($"t:{tid.Value:N}:dashboard:admin", cancellationToken);
        logger.LogInformation("Refreshed reporting summaries for tenant {TenantId} date {Date}", tid, date);
        return rows.Count;
    }

    private async Task UpsertDailyAsync(DateOnly date, TeamId? teamId, IReadOnlyList<AttendanceReportRow> rows, CancellationToken cancellationToken)
    {
        var expected = rows.Count;
        var onTime = rows.Count(r => r.Status == AttendanceStatus.OnTime);
        var late = rows.Count(r => r.Status == AttendanceStatus.Late);
        var partial = rows.Count(r => r.Status == AttendanceStatus.PartialAttendance);
        var absent = rows.Count(r => r.Status == AttendanceStatus.Absent);
        var excused = rows.Count(r => r.Status == AttendanceStatus.Excused);
        var pending = rows.Count(r => r.Status == AttendanceStatus.PendingReview);
        var present = onTime + late + partial;
        var connectedSec = rows.Sum(r => (long)r.ConnectedMinutes * 60L);

        var summary = await reportingStore.FindDailySummaryAsync(date, teamId, cancellationToken);
        if (summary is null)
        {
            summary = DailyAttendanceSummary.Open(date, teamId);
            reportingStore.AddDailySummary(summary);
        }

        summary.Update(expected, present, onTime, late, absent, excused, pending, connectedSec);
    }
}

/// <summary>Dispatches scheduled daily/weekly attendance summaries in the organization's time zone.</summary>
public sealed class SendScheduledSummariesJob(
    AppDbContext db,
    IReportingStore reportingStore,
    ITimeZoneConverter tz,
    INotificationService notifications,
    TimeProvider clock)
{
    public async Task<int> ExecuteForCurrentTenantAsync(CancellationToken cancellationToken = default)
    {
        var org = await reportingStore.GetCurrentOrganizationAsync(cancellationToken);
        if (org is null)
        {
            return 0;
        }

        var now = clock.GetUtcNow();
        var localDate = tz.ToLocalDate(now, org.TimeZoneId);
        var localTime = tz.ToLocalTime(now, org.TimeZoneId);
        var schedules = await reportingStore.ListReportSchedulesAsync(cancellationToken);
        var sent = 0;

        foreach (var schedule in schedules.Where(s => s.Enabled))
        {
            if (schedule.Frequency == ReportFrequency.Weekly && schedule.DayOfWeek is { } dow && localDate.DayOfWeek != dow)
            {
                continue;
            }

            if (localTime < schedule.SendAtLocalTime)
            {
                continue;
            }

            if (schedule.LastRunAt is { } lastRun && tz.ToLocalDate(lastRun, org.TimeZoneId) == localDate)
            {
                continue;
            }

            var summary = await reportingStore.FindDailySummaryAsync(localDate, null, cancellationToken);
            var expected = summary?.Expected ?? 0;
            var present = summary?.Present ?? 0;
            var rate = expected == 0 ? 100 : (int)Math.Round(present * 100.0 / expected);

            var adminUserIds = await db.Set<OrganizationMember>()
                .Where(m => m.Status == MembershipStatus.Active)
                .Select(m => m.UserId)
                .ToListAsync(cancellationToken);

            await notifications.DispatchManyAsync(
                adminUserIds,
                NotificationType.DailySummary,
                "reporting.daily_summary",
                new Dictionary<string, string>
                {
                    ["date"] = localDate.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
                    ["present"] = present.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    ["expected"] = expected.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    ["rate"] = rate.ToString(System.Globalization.CultureInfo.InvariantCulture),
                },
                cancellationToken: cancellationToken);

            schedule.MarkRun(now);
            sent++;
        }

        if (sent > 0)
        {
            await reportingStore.SaveChangesAsync(cancellationToken);
        }

        return sent;
    }
}
