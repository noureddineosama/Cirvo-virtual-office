using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;

namespace Cirvo.Application.Features.Scheduling;

internal sealed class UpdateScheduleRuleCommandHandler(
    ISchedulingStore store,
    ITimeZoneConverter tz,
    IAuditTrail audit,
    INotificationService notifications)
    : ICommandHandler<UpdateScheduleRuleCommand, int>
{
    public async Task<Result<int>> Handle(UpdateScheduleRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await store.FindRuleByIdAsync(request.RuleId, cancellationToken);
        if (rule is null)
        {
            return Error.NotFound(ErrorCodes.Scheduling.RuleNotFound, "Schedule rule not found.");
        }

        if (!tz.IsValidTimeZone(request.TimeZoneId))
        {
            return Error.Validation(ErrorCodes.Scheduling.InvalidTimeZone, "Invalid IANA time zone.");
        }

        var versions = await store.ListRuleVersionsAsync(rule.Id, cancellationToken);
        var previous = versions.Count > 0 ? versions[0] : null;
        var nextVersionNumber = (previous?.VersionNumber ?? 0) + 1;

        var beforeJson = previous is null ? "{}" : JsonSerializer.Serialize(new
        {
            rule.Name,
            previous.VersionNumber,
            previous.EffectiveFrom,
            previous.Days,
            previous.StartLocalTime,
            previous.EndLocalTime,
            previous.TimeZoneId,
            previous.GraceMinutes,
            previous.CountsTowardAttendance,
        });

        rule.UpdateDetails(request.Name, null, null);
        var nextVersion = ScheduleRuleVersion.Create(
            rule.Id,
            nextVersionNumber,
            request.EffectiveFrom,
            request.Days,
            request.StartLocalTime,
            request.EndLocalTime,
            request.TimeZoneId.Trim(),
            request.GraceMinutes,
            rule.Kind != ScheduleKind.OfficeHours && request.CountsTowardAttendance);

        store.AddRuleVersion(nextVersion);
        await store.SaveChangesAsync(cancellationToken);
        rule.SetCurrentVersion(nextVersion.Id);

        // Note: past/already-materialized sessions are NEVER rewritten. Changes apply forward from EffectiveFrom.
        audit.Record(
            AuditCategory.Schedule,
            "schedule.rule.updated",
            "ScheduleRule",
            rule.Id.Value.ToString(),
            beforeJson: beforeJson,
            afterJson: JsonSerializer.Serialize(new
            {
                rule.Name,
                nextVersion.VersionNumber,
                nextVersion.EffectiveFrom,
                nextVersion.Days,
                nextVersion.StartLocalTime,
                nextVersion.EndLocalTime,
                nextVersion.TimeZoneId,
                nextVersion.GraceMinutes,
                nextVersion.CountsTowardAttendance,
            }));

        await store.SaveChangesAsync(cancellationToken);

        var affectedUsers = await store.GetAffectedUserIdsAsync(rule.TeamId, cancellationToken);
        await notifications.DispatchManyAsync(
            affectedUsers,
            NotificationType.ScheduleChanged,
            "schedule.changed",
            new Dictionary<string, string> { ["name"] = rule.Name, ["change"] = "updated" },
            cancellationToken: cancellationToken);

        return nextVersionNumber;
    }
}
