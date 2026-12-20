using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Attendance;

internal sealed class RequestCorrectionCommandHandler(
    IAttendanceStore store,
    ICurrentUser currentUser,
    IAuditTrail audit)
    : ICommandHandler<RequestCorrectionCommand, Guid>
{
    public async Task<Result<Guid>> Handle(RequestCorrectionCommand request, CancellationToken cancellationToken)
    {
        var session = await store.FindAttendanceSessionByIdAsync(request.AttendanceSessionId, cancellationToken);
        if (session is null)
        {
            return Error.NotFound(ErrorCodes.Attendance.SessionNotFound, "Attendance session not found.");
        }

        if (currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized(ErrorCodes.Auth.Unauthenticated, "Sign in required.");
        }

        var requester = await store.GetMemberByUserIdAsync(userId, cancellationToken);
        if (requester is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Member not found.");
        }

        // Student can request review for own; Mentor can request edit for cohort members.
        var allowed = requester.Id == session.MemberId;
        if (!allowed && currentUser.HasPermission(Permissions.MembersView))
        {
            var cohort = await store.GetMentorCohortMemberIdsAsync(requester.Id, cancellationToken);
            allowed = cohort.Contains(session.MemberId);
        }

        if (!allowed)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "You can only request corrections for yourself or your cohort.");
        }

        var correction = CorrectionRequest.Open(session.Id, requester.Id, session.Status, request.RequestedStatus, request.Reason);
        store.AddCorrectionRequest(correction);
        audit.Record(AuditCategory.Attendance, "attendance.correction.requested", "CorrectionRequest", correction.Id.Value.ToString(), reason: request.Reason);
        await store.SaveChangesAsync(cancellationToken);
        return correction.Id.Value;
    }
}
