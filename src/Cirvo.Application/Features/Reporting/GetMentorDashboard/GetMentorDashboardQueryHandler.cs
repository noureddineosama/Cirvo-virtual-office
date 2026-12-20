using System.Globalization;
using System.Text;
using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Services;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Reporting.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Reporting;

internal sealed class GetMentorDashboardQueryHandler(
    IReportingStore store,
    ICurrentUser currentUser,
    TimeProvider clock)
    : IQueryHandler<GetMentorDashboardQuery, MentorDashboardDto>
{
    public async Task<Result<MentorDashboardDto>> Handle(GetMentorDashboardQuery request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized(ErrorCodes.Auth.Unauthenticated, "Sign in required.");
        }

        var mentor = await store.GetMemberByUserIdAsync(userId, cancellationToken);
        if (mentor is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Member not found.");
        }

        var now = clock.GetUtcNow();
        var from = request.FromUtc ?? now.AddDays(-30);
        var to = request.ToUtc ?? now.AddDays(1);
        var policy = await store.GetLatestAttendancePolicyAsync(cancellationToken);
        var minPercent = policy?.MinAttendancePercent ?? 80;

        var cohortIds = await store.GetMentorCohortMemberIdsAsync(mentor.Id, cancellationToken);
        var cohortRows = cohortIds.Count == 0
            ? []
            : await store.QueryAttendanceReportRowsAsync(from, to, null, cohortIds, includeOptional: false, cancellationToken);

        var studentsPresent = cohortRows
            .Where(r => r.Status is AttendanceStatus.OnTime or AttendanceStatus.Late or AttendanceStatus.PartialAttendance)
            .Select(r => r.MemberId)
            .Distinct()
            .Count();

        var followUp = cohortRows
            .GroupBy(r => (r.MemberId, r.MemberName))
            .Select(g =>
            {
                var total = g.Count();
                var attended = g.Count(x => x.Status is AttendanceStatus.OnTime or AttendanceStatus.Late or AttendanceStatus.PartialAttendance or AttendanceStatus.Excused);
                var pct = total == 0 ? 100m : Math.Round((decimal)attended * 100m / total, 2);
                var absent = g.Count(x => x.Status == AttendanceStatus.Absent);
                var late = g.Count(x => x.Status == AttendanceStatus.Late);
                return new FollowUpStudentDto(g.Key.MemberId, g.Key.MemberName, pct, absent, late);
            })
            .Where(f => f.AttendancePercent < minPercent || f.AbsentCount > 0)
            .OrderBy(f => f.AttendancePercent)
            .ToList();

        var ownRows = await store.QueryAttendanceReportRowsAsync(from, to, null, [mentor.Id], includeOptional: false, cancellationToken);
        var ownScheduled = ownRows.Count;
        var ownAttended = ownRows.Count(r => r.Status is AttendanceStatus.OnTime or AttendanceStatus.Late or AttendanceStatus.PartialAttendance or AttendanceStatus.Excused);
        var ownPct = ownScheduled == 0 ? 100m : Math.Round((decimal)ownAttended * 100m / ownScheduled, 2);
        var ownAvgLate = ownRows.Count == 0 ? 0m : Math.Round((decimal)ownRows.Average(r => r.CountedLatenessMinutes), 2);
        var ownHours = Math.Round((decimal)ownRows.Sum(r => r.ConnectedMinutes) / 60m, 2);

        return new MentorDashboardDto(
            studentsPresent,
            followUp,
            new OwnAttendanceKpiDto(ownScheduled, ownAttended, ownPct, ownAvgLate, ownHours));
    }
}
