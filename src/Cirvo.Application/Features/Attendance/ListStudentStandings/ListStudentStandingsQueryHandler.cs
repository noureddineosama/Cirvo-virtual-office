using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Attendance;

internal sealed class ListStudentStandingsQueryHandler(IAttendanceStore store, ICurrentUser currentUser)
    : IQueryHandler<ListStudentStandingsQuery, IReadOnlyList<StudentStandingDto>>
{
    public async Task<Result<IReadOnlyList<StudentStandingDto>>> Handle(ListStudentStandingsQuery request, CancellationToken cancellationToken)
    {
        var standings = await store.ListStudentStandingsAsync(request.Period, request.MemberId, cancellationToken);

        if (!currentUser.HasPermission(Permissions.AttendanceAdjust) && currentUser.UserId is { } userId)
        {
            var caller = await store.GetMemberByUserIdAsync(userId, cancellationToken);
            if (caller is null)
            {
                return Array.Empty<StudentStandingDto>();
            }

            var allowed = new HashSet<MemberId> { caller.Id };
            if (currentUser.HasPermission(Permissions.MembersView))
            {
                foreach (var id in await store.GetMentorCohortMemberIdsAsync(caller.Id, cancellationToken))
                {
                    allowed.Add(id);
                }
            }

            standings = standings.Where(s => allowed.Contains(s.MemberId)).ToList();
        }

        return standings.Select(s => new StudentStandingDto(
            s.Id.Value,
            s.MemberId.Value,
            s.TeamId?.Value,
            s.Period,
            s.PeriodStart,
            s.Standing,
            s.AttendancePercent,
            s.ComputedAt)).ToList();
    }
}
