using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

internal sealed class GetMyScheduleQueryHandler(
    ISchedulingStore store,
    ICurrentUser currentUser,
    ITimeZoneConverter tz,
    TimeProvider clock)
    : IQueryHandler<GetMyScheduleQuery, MyScheduleDto>
{
    public async Task<Result<MyScheduleDto>> Handle(GetMyScheduleQuery request, CancellationToken cancellationToken)
    {
        var org = await store.GetCurrentOrganizationAsync(cancellationToken);
        var timeZoneId = org?.TimeZoneId ?? "UTC";
        var weekStartsOn = org?.WeekStartsOn ?? DayOfWeek.Saturday;

        var fromUtc = request.FromUtc ?? clock.GetUtcNow().AddDays(-1);
        var toUtc = request.ToUtc ?? clock.GetUtcNow().AddDays(14);

        var sessions = await store.ListSessionsAsync(fromUtc, toUtc, null, includeOptional: true, cancellationToken);
        IReadOnlyList<Absence> approvedAbsences = [];

        if (currentUser.UserId is { } userId)
        {
            var member = await store.GetMemberByUserIdAsync(userId, cancellationToken);
            if (member is not null)
            {
                if (!currentUser.HasPermission(Permissions.SchedulesManage))
                {
                    var allowedTeams = (await store.GetMemberTeamIdsAsync(member.Id, cancellationToken))
                        .Concat(await store.GetMentorTeamIdsAsync(member.Id, cancellationToken))
                        .ToHashSet();
                    sessions = sessions.Where(s => s.TeamId is null || allowedTeams.Contains(s.TeamId.Value)).ToList();
                }

                approvedAbsences = await store.ListAbsencesAsync(member.Id, AbsenceStatus.Approved, cancellationToken);
            }
        }

        var fromDate = tz.ToLocalDate(fromUtc, timeZoneId);
        var toDate = tz.ToLocalDate(toUtc, timeZoneId);
        var holidays = await store.ListHolidaysAsync(fromDate, toDate, cancellationToken);

        return new MyScheduleDto(
            timeZoneId,
            weekStartsOn,
            sessions.Where(s => s.CountsTowardAttendance).Select(SchedulingHelpers.ToDto).ToList(),
            sessions.Where(s => !s.CountsTowardAttendance).Select(SchedulingHelpers.ToDto).ToList(),
            holidays.Select(h => new HolidayDto(h.Id.Value, h.Name, h.Date, h.TeamId?.Value)).ToList(),
            approvedAbsences.Select(a => new AbsenceDto(a.Id.Value, a.MemberId.Value, a.FromDate, a.ToDate, a.Reason, a.Status, a.DecidedByMemberId?.Value)).ToList());
    }
}
