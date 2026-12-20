using System.Text.Json;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Scheduling.Entities;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cirvo.Infrastructure.Jobs;

/// <summary>
/// Recurring background job that materializes <see cref="ScheduledSession"/> rows N days ahead
/// with UTC times and an immutable policy snapshot. Past sessions are never rewritten.
/// </summary>
public sealed class ScheduleSessionGeneratorJob(
    AppDbContext db,
    ITimeZoneConverter tz,
    TimeProvider clock,
    ILogger<ScheduleSessionGeneratorJob> logger)
{
    public async Task<int> ExecuteForCurrentTenantAsync(int daysAhead = 14, CancellationToken cancellationToken = default)
    {
        var now = clock.GetUtcNow();
        var policy = await db.Set<AttendancePolicy>()
            .OrderByDescending(p => p.Version)
            .FirstOrDefaultAsync(cancellationToken);

        var heartbeatSeconds = policy?.HeartbeatSeconds ?? 30;
        var minAttendancePercent = policy?.MinAttendancePercent ?? 80;
        var verificationWindowMinutes = policy?.VerificationWindowMinutes ?? 30;
        var disconnectGraceSeconds = policy?.DisconnectGraceSeconds ?? 90;
        var earlyJoinWindowMinutes = policy?.EarlyJoinWindowMinutes ?? 15;

        var rules = await db.Set<ScheduleRule>()
            .Include(r => r.Versions)
            .Where(r => r.EndedAt == null)
            .ToListAsync(cancellationToken);

        var baseDate = DateOnly.FromDateTime(now.UtcDateTime);
        var endDate = baseDate.AddDays(Math.Clamp(daysAhead, 1, 90));
        var holidays = await db.Set<Holiday>()
            .Where(h => h.Date >= baseDate.AddDays(-1) && h.Date <= endDate.AddDays(1))
            .ToListAsync(cancellationToken);

        var created = 0;
        foreach (var rule in rules.Where(r => r.Versions.Count > 0))
        {
            var versionsByEffective = rule.Versions
                .OrderByDescending(v => v.EffectiveFrom)
                .ThenByDescending(v => v.VersionNumber)
                .ToList();

            for (var date = baseDate; date <= endDate; date = date.AddDays(1))
            {
                var version = versionsByEffective.FirstOrDefault(v => v.EffectiveFrom <= date);
                if (version is null)
                {
                    continue;
                }

                var dayFlag = ToWeekDay(date.DayOfWeek);
                if ((version.Days & dayFlag) == 0)
                {
                    continue;
                }

                if (holidays.Any(h => h.Date == date && (h.TeamId is null || h.TeamId == rule.TeamId)))
                {
                    continue;
                }

                var (startsUtc, endsUtc) = tz.ResolveLocalOccurrence(date, version.StartLocalTime, version.EndLocalTime, version.TimeZoneId);
                if (endsUtc <= now)
                {
                    continue;
                }

                var exists = await db.Set<ScheduledSession>()
                    .AnyAsync(s => s.RuleId == rule.Id && s.StartsAtUtc == startsUtc, cancellationToken);
                if (exists)
                {
                    continue;
                }

                var snapshotJson = JsonSerializer.Serialize(new
                {
                    GraceMinutes = version.GraceMinutes,
                    HeartbeatSeconds = heartbeatSeconds,
                    MinAttendancePercent = minAttendancePercent,
                    VerificationWindowMinutes = verificationWindowMinutes,
                    DisconnectGraceSeconds = disconnectGraceSeconds,
                    EarlyJoinWindowMinutes = earlyJoinWindowMinutes,
                });

                db.Set<ScheduledSession>().Add(ScheduledSession.Materialize(
                    rule.Id,
                    version.Id,
                    rule.Kind,
                    rule.Name,
                    startsUtc,
                    endsUtc,
                    version.TimeZoneId,
                    version.GraceMinutes,
                    snapshotJson,
                    endsUtc.AddMinutes(verificationWindowMinutes),
                    rule.TeamId,
                    rule.WorkspaceId,
                    rule.RoomId,
                    version.CountsTowardAttendance));

                created++;
            }
        }

        if (created > 0)
        {
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Materialized {Count} scheduled sessions", created);
        }

        return created;
    }

    private static WeekDays ToWeekDay(DayOfWeek day) => day switch
    {
        DayOfWeek.Monday => WeekDays.Monday,
        DayOfWeek.Tuesday => WeekDays.Tuesday,
        DayOfWeek.Wednesday => WeekDays.Wednesday,
        DayOfWeek.Thursday => WeekDays.Thursday,
        DayOfWeek.Friday => WeekDays.Friday,
        DayOfWeek.Saturday => WeekDays.Saturday,
        DayOfWeek.Sunday => WeekDays.Sunday,
        _ => WeekDays.None,
    };
}
