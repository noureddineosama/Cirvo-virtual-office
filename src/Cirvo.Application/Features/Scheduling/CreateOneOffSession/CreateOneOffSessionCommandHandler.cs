using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

internal sealed class CreateOneOffSessionCommandHandler(
    ISchedulingStore store,
    ITimeZoneConverter tz,
    IAuditTrail audit)
    : ICommandHandler<CreateOneOffSessionCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateOneOffSessionCommand request, CancellationToken cancellationToken)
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
        var verificationWindowMinutes = policy?.VerificationWindowMinutes ?? 30;
        var countsTowardAttendance = request.Kind != ScheduleKind.OfficeHours && request.CountsTowardAttendance;

        var (startsUtc, endsUtc) = tz.ResolveLocalOccurrence(request.LocalDate, request.StartLocalTime, request.EndLocalTime, timeZoneId);
        var snapshotJson = JsonSerializer.Serialize(new
        {
            GraceMinutes = graceMinutes,
            HeartbeatSeconds = policy?.HeartbeatSeconds ?? 30,
            MinAttendancePercent = policy?.MinAttendancePercent ?? 80,
            VerificationWindowMinutes = verificationWindowMinutes,
            DisconnectGraceSeconds = policy?.DisconnectGraceSeconds ?? 90,
            EarlyJoinWindowMinutes = policy?.EarlyJoinWindowMinutes ?? 15,
        });

        var session = ScheduledSession.Materialize(
            null,
            null,
            request.Kind,
            request.Title,
            startsUtc,
            endsUtc,
            timeZoneId,
            graceMinutes,
            snapshotJson,
            endsUtc.AddMinutes(verificationWindowMinutes),
            request.TeamId,
            request.WorkspaceId,
            request.RoomId,
            countsTowardAttendance);

        store.AddSession(session);
        audit.Record(AuditCategory.Schedule, "session.created", "ScheduledSession", session.Id.Value.ToString());
        await store.SaveChangesAsync(cancellationToken);
        return session.Id.Value;
    }
}
