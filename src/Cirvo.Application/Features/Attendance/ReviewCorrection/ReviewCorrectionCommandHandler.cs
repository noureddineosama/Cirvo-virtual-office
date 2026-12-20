using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Attendance;

internal sealed class ReviewCorrectionCommandHandler(
    IAttendanceStore store,
    ICurrentUser currentUser,
    TimeProvider clock,
    IAuditTrail audit,
    INotificationService notifications)
    : ICommandHandler<ReviewCorrectionCommand>
{
    public async Task<Result> Handle(ReviewCorrectionCommand request, CancellationToken cancellationToken)
    {
        var correction = await store.FindCorrectionRequestByIdAsync(request.CorrectionRequestId, cancellationToken);
        if (correction is null)
        {
            return Error.NotFound(ErrorCodes.Attendance.CorrectionNotFound, "Correction request not found.");
        }

        if (correction.State != CorrectionState.Pending)
        {
            return Error.Conflict(ErrorCodes.Attendance.CorrectionAlreadyDecided, "Correction request has already been decided.");
        }

        if (currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized(ErrorCodes.Auth.Unauthenticated, "Sign in required.");
        }

        var reviewer = await store.GetMemberByUserIdAsync(userId, cancellationToken);
        if (reviewer is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Member not found.");
        }

        var now = clock.GetUtcNow();
        if (request.Approve)
        {
            var session = await store.FindAttendanceSessionByIdAsync(correction.AttendanceSessionId, cancellationToken);
            if (session is null)
            {
                return Error.NotFound(ErrorCodes.Attendance.SessionNotFound, "Attendance session not found.");
            }

            var previousStatus = session.Status;
            var beforeJson = JsonSerializer.Serialize(new { session.Status, session.ConnectedSeconds, session.CountedLatenessSeconds });
            session.ApplyManualStatus(correction.RequestedStatus);
            var afterJson = JsonSerializer.Serialize(new { session.Status, session.ConnectedSeconds, session.CountedLatenessSeconds });

            correction.Approve(reviewer.Id, now, request.ReviewNote);
            store.AddAdjustment(AttendanceAdjustment.Apply(
                session.Id,
                previousStatus,
                correction.RequestedStatus,
                correction.Reason,
                reviewer.Id,
                correction.Id,
                beforeJson,
                afterJson,
                now));

            audit.Record(
                AuditCategory.Attendance,
                "attendance.correction.approved",
                "CorrectionRequest",
                correction.Id.Value.ToString(),
                reason: request.ReviewNote ?? correction.Reason,
                beforeJson: beforeJson,
                afterJson: afterJson);
        }
        else
        {
            correction.Reject(reviewer.Id, now, request.ReviewNote);
            audit.Record(
                AuditCategory.Attendance,
                "attendance.correction.rejected",
                "CorrectionRequest",
                correction.Id.Value.ToString(),
                reason: request.ReviewNote);
        }

        await store.SaveChangesAsync(cancellationToken);

        var requesterMember = await store.GetMemberByIdAsync(correction.RequesterMemberId, cancellationToken);
        if (requesterMember is not null)
        {
            await notifications.DispatchAsync(
                requesterMember.UserId,
                NotificationType.CorrectionDecided,
                "attendance.correction_decided",
                new Dictionary<string, string>
                {
                    ["decision"] = request.Approve ? "approved" : "rejected",
                    ["status"] = correction.RequestedStatus.ToString(),
                },
                cancellationToken: cancellationToken);
        }

        return Result.Success();
    }
}
