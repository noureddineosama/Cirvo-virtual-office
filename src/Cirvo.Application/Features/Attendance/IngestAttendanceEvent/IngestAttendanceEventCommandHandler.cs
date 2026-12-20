using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Attendance.Services;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Attendance;

internal sealed class IngestAttendanceEventCommandHandler(
    IAttendanceStore store,
    ITimeZoneConverter tz,
    TimeProvider clock,
    ICurrentUser currentUser,
    INotificationService notifications)
    : ICommandHandler<IngestAttendanceEventCommand, AttendanceSessionDto>
{
    public async Task<Result<AttendanceSessionDto>> Handle(IngestAttendanceEventCommand request, CancellationToken cancellationToken)
    {
        var scheduledSession = await store.FindScheduledSessionByIdAsync(request.SessionId, cancellationToken);
        if (scheduledSession is null)
        {
            return Error.NotFound(ErrorCodes.Attendance.SessionNotFound, "Scheduled session not found.");
        }

        var member = await store.GetMemberByIdAsync(request.MemberId, cancellationToken);
        if (member is null)
        {
            return Error.NotFound(ErrorCodes.Auth.MemberNotFound, "Member not found.");
        }

        // Only Org Admins can supply a server timestamp override (e.g., for testing/replay) or ingest for another member.
        var isAdmin = currentUser.HasPermission(Permissions.AttendanceAdjust);
        if (!isAdmin && currentUser.UserId != member.UserId)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Cannot ingest attendance events for another member.");
        }

        var serverNow = isAdmin && request.ServerTimestampOverride is { } ov ? ov : clock.GetUtcNow();

        // Append-only and idempotent by event_id.
        if (!await store.EventExistsAsync(request.EventId, cancellationToken))
        {
            var ev = AttendanceEvent.Record(
                request.EventId,
                scheduledSession.Id,
                request.MemberId,
                request.Type,
                serverNow,
                request.ClientReportedAt,
                request.ConnectionId);
            store.AddEvent(ev);
            await store.SaveChangesAsync(cancellationToken);
        }

        var attendance = await RecalculateOneAsync(scheduledSession, member.Id, serverNow, store, tz, cancellationToken);
        await store.SaveChangesAsync(cancellationToken);

        if (attendance.Status == AttendanceStatus.Late && request.Type == AttendanceEventType.Heartbeat)
        {
            await notifications.DispatchAsync(
                member.UserId,
                NotificationType.LatenessAlert,
                "attendance.lateness_alert",
                new Dictionary<string, string>
                {
                    ["session"] = scheduledSession.Title,
                    ["minutes"] = (attendance.CountedLatenessSeconds / 60).ToString(System.Globalization.CultureInfo.InvariantCulture),
                },
                cancellationToken: cancellationToken);
        }

        return AttendanceHelpers.ToDto(attendance);
    }

    internal static async Task<AttendanceSession> RecalculateOneAsync(
        Domain.Scheduling.Entities.ScheduledSession scheduledSession,
        MemberId memberId,
        DateTimeOffset nowUtc,
        IAttendanceStore store,
        ITimeZoneConverter tz,
        CancellationToken cancellationToken)
    {
        var events = await store.ListEventsAsync(scheduledSession.Id, memberId, cancellationToken);
        var signals = events.Select(AttendanceHelpers.ToSignal).ToList();
        var policy = AttendanceHelpers.ParsePolicySnapshot(scheduledSession);
        var localDate = tz.ToLocalDate(scheduledSession.StartsAtUtc, scheduledSession.TimeZoneId);
        var hasApprovedAbsence = await store.HasApprovedAbsenceOnDateAsync(memberId, localDate, cancellationToken);

        var calc = AttendanceCalculator.Calculate(new AttendanceCalculationInput(
            scheduledSession.StartsAtUtc,
            scheduledSession.EndsAtUtc,
            policy,
            signals,
            hasApprovedAbsence,
            nowUtc));

        var attendance = await store.FindAttendanceSessionAsync(scheduledSession.Id, memberId, cancellationToken);
        if (attendance is null)
        {
            attendance = AttendanceSession.Expect(scheduledSession.Id, memberId, scheduledSession.VerificationWindowEndsAtUtc);
            store.AddAttendanceSession(attendance);
        }

        // Preserve manual adjustment status if an admin has already explicitly adjusted this record.
        var latestAdjustment = attendance.Adjustments.OrderByDescending(a => a.CreatedAt).FirstOrDefault();
        var effectiveStatus = latestAdjustment is not null ? latestAdjustment.NewStatus : calc.Status;

        attendance.ApplyCalculation(
            effectiveStatus,
            calc.FirstVerifiedJoinAt,
            calc.LastLeftAt,
            calc.RawLatenessSeconds,
            calc.CountedLatenessSeconds,
            calc.ConnectedSeconds,
            calc.DisconnectedSeconds,
            calc.BreakSeconds,
            calc.IdleSeconds,
            calc.AudioSeconds,
            calc.VideoSeconds,
            calc.DisconnectCount,
            calc.LeftEarlySeconds);

        var intervals = calc.Intervals
            .Select(i => ConnectionInterval.Open(attendance.Id, i.Kind, i.StartedAt, i.ConnectionId, i.EndedAt))
            .ToList();
        await store.ReplaceIntervalsAsync(attendance.Id, intervals, cancellationToken);

        return attendance;
    }
}
