using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Attendance;

internal sealed class ListAttendanceSessionsQueryHandler(IAttendanceStore store, ICurrentUser currentUser)
    : IQueryHandler<ListAttendanceSessionsQuery, IReadOnlyList<AttendanceSessionDto>>
{
    public async Task<Result<IReadOnlyList<AttendanceSessionDto>>> Handle(ListAttendanceSessionsQuery request, CancellationToken cancellationToken)
    {
        var sessions = await store.ListAttendanceSessionsAsync(request.ScheduledSessionId, request.MemberId, request.FromUtc, request.ToUtc, cancellationToken);

        if (!currentUser.HasPermission(Permissions.AttendanceAdjust) && currentUser.UserId is { } userId)
        {
            var caller = await store.GetMemberByUserIdAsync(userId, cancellationToken);
            if (caller is null)
            {
                return Array.Empty<AttendanceSessionDto>();
            }

            var allowedMembers = new HashSet<MemberId> { caller.Id };
            if (currentUser.HasPermission(Permissions.MembersView))
            {
                foreach (var cohortMemberId in await store.GetMentorCohortMemberIdsAsync(caller.Id, cancellationToken))
                {
                    allowedMembers.Add(cohortMemberId);
                }
            }

            sessions = sessions.Where(s => allowedMembers.Contains(s.MemberId)).ToList();
        }

        return sessions.Select(AttendanceHelpers.ToDto).ToList();
    }
}
