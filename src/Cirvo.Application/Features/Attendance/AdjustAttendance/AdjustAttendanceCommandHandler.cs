using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Attendance;

internal sealed class AdjustAttendanceCommandHandler(
    IAttendanceStore store,
    ICurrentUser currentUser,
    TimeProvider clock,
    IAuditTrail audit)
    : ICommandHandler<AdjustAttendanceCommand, Guid>
{
    public async Task<Result<Guid>> Handle(AdjustAttendanceCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Reason))
        {
            return Error.Validation(ErrorCodes.Attendance.AdjustmentReasonRequired, "A reason is required to adjust attendance.");
        }

        var session = await store.FindAttendanceSessionByIdAsync(request.AttendanceSessionId, cancellationToken);
        if (session is null)
        {
            return Error.NotFound(ErrorCodes.Attendance.SessionNotFound, "Attendance session not found.");
        }

        if (currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized(ErrorCodes.Auth.Unauthenticated, "Sign in required.");
        }

        var adjuster = await store.GetMemberByUserIdAsync(userId, cancellationToken);
        if (adjuster is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Member not found.");
        }

        if (adjuster.Id == session.MemberId)
        {
            return Error.Forbidden(ErrorCodes.Attendance.SelfAdjustmentForbidden, "You cannot directly adjust your own attendance.");
        }

        var now = clock.GetUtcNow();
        var previousStatus = session.Status;
        var beforeJson = JsonSerializer.Serialize(new { session.Status, session.ConnectedSeconds, session.CountedLatenessSeconds, session.IsFinal });

        session.ApplyManualStatus(request.NewStatus);
        var afterJson = JsonSerializer.Serialize(new { session.Status, session.ConnectedSeconds, session.CountedLatenessSeconds, session.IsFinal });

        var adjustment = AttendanceAdjustment.Apply(
            session.Id,
            previousStatus,
            request.NewStatus,
            request.Reason,
            adjuster.Id,
            null,
            beforeJson,
            afterJson,
            now);

        store.AddAdjustment(adjustment);
        audit.Record(
            AuditCategory.Attendance,
            "attendance.adjusted",
            "AttendanceSession",
            session.Id.Value.ToString(),
            reason: request.Reason,
            beforeJson: beforeJson,
            afterJson: afterJson);

        await store.SaveChangesAsync(cancellationToken);
        return adjustment.Id.Value;
    }
}
