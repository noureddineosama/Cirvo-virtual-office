using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;

namespace Cirvo.Application.Features.Scheduling;

internal sealed class CreateScheduleRuleCommandHandler(
    ISchedulingStore store,
    ITimeZoneConverter tz,
    IAuditTrail audit,
    INotificationService notifications)
    : ICommandHandler<CreateScheduleRuleCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateScheduleRuleCommand request, CancellationToken cancellationToken)
    {
        var org = await store.GetCurrentOrganizationAsync(cancellationToken);
        if (org is null)
        {
            return Error.NotFound(ErrorCodes.Organization.NotFound, "Organization not found.");
        }

        if (!org.CanCreateContent)
        {
            return Error.Forbidden(ErrorCodes.Organization.CannotCreateContent, "Organization cannot create content.");
        }

        var timeZoneId = string.IsNullOrWhiteSpace(request.TimeZoneId) ? org.TimeZoneId : request.TimeZoneId.Trim();
        if (!tz.IsValidTimeZone(timeZoneId))
        {
            return Error.Validation(ErrorCodes.Scheduling.InvalidTimeZone, "Invalid IANA time zone.");
        }

        var policy = await store.GetLatestAttendancePolicyAsync(cancellationToken);
        var graceMinutes = request.GraceMinutes ?? policy?.GraceMinutes ?? 10;
        var countsTowardAttendance = request.Kind != ScheduleKind.OfficeHours && request.CountsTowardAttendance;

        var rule = ScheduleRule.Create(request.Name, request.Kind, request.Audience, request.TeamId, request.WorkspaceId, request.RoomId);
        var version = ScheduleRuleVersion.Create(
            rule.Id,
            1,
            request.EffectiveFrom,
            request.Days,
            request.StartLocalTime,
            request.EndLocalTime,
            timeZoneId,
            graceMinutes,
            countsTowardAttendance);

        store.AddRule(rule);
        store.AddRuleVersion(version);

        if (request.MemberIds is { Count: > 0 })
        {
            foreach (var memberId in request.MemberIds.Distinct())
            {
                store.AddRuleMember(ScheduleRuleMember.Add(rule.Id, memberId));
            }
        }

        // Persist rule + version first to break the circular FK (current_version_id <-> rule_id), then point current_version_id.
        await store.SaveChangesAsync(cancellationToken);
        rule.SetCurrentVersion(version.Id);

        audit.Record(
            AuditCategory.Schedule,
            "schedule.rule.created",
            "ScheduleRule",
            rule.Id.Value.ToString(),
            afterJson: JsonSerializer.Serialize(new { rule.Name, request.EffectiveFrom, request.Days, request.StartLocalTime, request.EndLocalTime, timeZoneId, graceMinutes, countsTowardAttendance }));

        await store.SaveChangesAsync(cancellationToken);

        var affectedUsers = await store.GetAffectedUserIdsAsync(request.TeamId, cancellationToken);
        await notifications.DispatchManyAsync(
            affectedUsers,
            NotificationType.ScheduleChanged,
            "schedule.changed",
            new Dictionary<string, string> { ["name"] = rule.Name, ["change"] = "created" },
            cancellationToken: cancellationToken);

        return rule.Id.Value;
    }
}
