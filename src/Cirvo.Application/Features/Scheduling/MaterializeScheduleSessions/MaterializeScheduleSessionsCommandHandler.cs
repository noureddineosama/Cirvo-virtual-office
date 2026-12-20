using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

internal sealed class MaterializeScheduleSessionsCommandHandler(
    ISchedulingStore store,
    ITimeZoneConverter tz,
    TimeProvider clock)
    : ICommandHandler<MaterializeScheduleSessionsCommand, MaterializeSessionsResultDto>
{
    public async Task<Result<MaterializeSessionsResultDto>> Handle(MaterializeScheduleSessionsCommand request, CancellationToken cancellationToken)
    {
        var daysAhead = Math.Clamp(request.DaysAhead, 1, 90);
        var now = clock.GetUtcNow();
        var org = await store.GetCurrentOrganizationAsync(cancellationToken);
        var policy = await store.GetLatestAttendancePolicyAsync(cancellationToken);

        var heartbeatSeconds = policy?.HeartbeatSeconds ?? 30;
        var minAttendancePercent = policy?.MinAttendancePercent ?? 80;
        var verificationWindowMinutes = policy?.VerificationWindowMinutes ?? 30;
        var disconnectGraceSeconds = policy?.DisconnectGraceSeconds ?? 90;
        var earlyJoinWindowMinutes = policy?.EarlyJoinWindowMinutes ?? 15;

        var rules = await store.ListRulesAsync(cancellationToken);
        var defaultTz = org?.TimeZoneId ?? "UTC";
        var baseDate = request.StartDate ?? tz.ToLocalDate(now, defaultTz);
        var endDate = baseDate.AddDays(daysAhead);

        var holidays = await store.ListHolidaysAsync(baseDate.AddDays(-1), endDate.AddDays(1), cancellationToken);
        var created = 0;

        foreach (var rule in rules.Where(r => r.EndedAt is null && r.Versions.Count > 0))
        {
            var versionsByEffective = rule.Versions
                .OrderByDescending(v => v.EffectiveFrom)
                .ThenByDescending(v => v.VersionNumber)
                .ToList();

            for (var date = baseDate; date <= endDate; date = date.AddDays(1))
            {
                var activeVersion = versionsByEffective.FirstOrDefault(v => v.EffectiveFrom <= date);
                if (activeVersion is null)
                {
                    continue;
                }

                var flag = SchedulingHelpers.ToWeekDayFlag(date.DayOfWeek);
                if ((activeVersion.Days & flag) == 0)
                {
                    continue;
                }

                // Skip organization-wide or team-specific holidays.
                var isHoliday = holidays.Any(h => h.Date == date && (h.TeamId is null || h.TeamId == rule.TeamId));
                if (isHoliday)
                {
                    continue;
                }

                var (startsUtc, endsUtc) = tz.ResolveLocalOccurrence(date, activeVersion.StartLocalTime, activeVersion.EndLocalTime, activeVersion.TimeZoneId);

                // Never materialize in the past if no explicit start date was requested, and never overwrite existing sessions.
                if (request.StartDate is null && endsUtc <= now)
                {
                    continue;
                }

                if (await store.SessionExistsForRuleAtAsync(rule.Id, startsUtc, cancellationToken))
                {
                    continue;
                }

                var snapshotJson = JsonSerializer.Serialize(new
                {
                    GraceMinutes = activeVersion.GraceMinutes,
                    HeartbeatSeconds = heartbeatSeconds,
                    MinAttendancePercent = minAttendancePercent,
                    VerificationWindowMinutes = verificationWindowMinutes,
                    DisconnectGraceSeconds = disconnectGraceSeconds,
                    EarlyJoinWindowMinutes = earlyJoinWindowMinutes,
                });

                var session = ScheduledSession.Materialize(
                    rule.Id,
                    activeVersion.Id,
                    rule.Kind,
                    rule.Name,
                    startsUtc,
                    endsUtc,
                    activeVersion.TimeZoneId,
                    activeVersion.GraceMinutes,
                    snapshotJson,
                    endsUtc.AddMinutes(verificationWindowMinutes),
                    rule.TeamId,
                    rule.WorkspaceId,
                    rule.RoomId,
                    activeVersion.CountsTowardAttendance);

                store.AddSession(session);
                created++;
            }
        }

        if (created > 0)
        {
            await store.SaveChangesAsync(cancellationToken);
        }

        return new MaterializeSessionsResultDto(created);
    }
}
