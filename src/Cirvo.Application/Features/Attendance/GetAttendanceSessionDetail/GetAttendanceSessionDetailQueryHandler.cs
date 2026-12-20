using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Attendance;

internal sealed class GetAttendanceSessionDetailQueryHandler(IAttendanceStore store, ICurrentUser currentUser)
    : IQueryHandler<GetAttendanceSessionDetailQuery, AttendanceSessionDetailDto>
{
    public async Task<Result<AttendanceSessionDetailDto>> Handle(GetAttendanceSessionDetailQuery request, CancellationToken cancellationToken)
    {
        var session = await store.FindAttendanceSessionByIdAsync(request.AttendanceSessionId, cancellationToken);
        if (session is null)
        {
            return Error.NotFound(ErrorCodes.Attendance.SessionNotFound, "Attendance session not found.");
        }

        if (!currentUser.HasPermission(Permissions.AttendanceAdjust) && currentUser.UserId is { } userId)
        {
            var caller = await store.GetMemberByUserIdAsync(userId, cancellationToken);
            if (caller is null)
            {
                return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Access denied.");
            }

            var allowed = caller.Id == session.MemberId;
            if (!allowed && currentUser.HasPermission(Permissions.MembersView))
            {
                var cohort = await store.GetMentorCohortMemberIdsAsync(caller.Id, cancellationToken);
                allowed = cohort.Contains(session.MemberId);
            }

            if (!allowed)
            {
                return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Access denied.");
            }
        }

        return new AttendanceSessionDetailDto(
            AttendanceHelpers.ToDto(session),
            session.Intervals.OrderBy(i => i.StartedAt).Select(i => new ConnectionIntervalDto(i.Id.Value, i.Kind, i.StartedAt, i.EndedAt, i.ConnectionId)).ToList(),
            session.Adjustments.OrderByDescending(a => a.CreatedAt).Select(a => new AttendanceAdjustmentDto(a.Id.Value, a.PreviousStatus, a.NewStatus, a.Reason, a.AdjustedByMemberId.Value, a.CorrectionRequestId?.Value, a.CreatedAt)).ToList(),
            session.CorrectionRequests.OrderByDescending(c => c.CreatedAt).Select(AttendanceHelpers.ToDto).ToList());
    }
}
