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

internal sealed class GetAttendanceReportQueryHandler(IReportingStore store, ICurrentUser currentUser)
    : IQueryHandler<GetAttendanceReportQuery, AttendanceReportDto>
{
    public async Task<Result<AttendanceReportDto>> Handle(GetAttendanceReportQuery request, CancellationToken cancellationToken)
    {
        var allowedResult = await ReportingHelpers.ResolveAllowedMembersAsync(store, currentUser, request.MemberId, cancellationToken);
        if (allowedResult.IsFailure)
        {
            return allowedResult.Error;
        }

        // If a mentor passes a teamId outside their assigned cohorts, reject it server-side.
        if (request.TeamId is { } tid && !currentUser.HasPermission(Permissions.ReportsSchedule) && currentUser.UserId is { } uid)
        {
            var caller = await store.GetMemberByUserIdAsync(uid, cancellationToken);
            if (caller is not null && currentUser.HasPermission(Permissions.ReportsExport))
            {
                var mentorTeams = await store.GetMentorTeamIdsAsync(caller.Id, cancellationToken);
                if (!mentorTeams.Contains(tid))
                {
                    return Error.Forbidden(ErrorCodes.Auth.Forbidden, "You cannot view reports for another cohort.");
                }
            }
        }

        var rows = await store.QueryAttendanceReportRowsAsync(
            request.FromUtc,
            request.ToUtc,
            request.TeamId,
            allowedResult.Value,
            request.IncludeOptional,
            cancellationToken);

        return new AttendanceReportDto(
            rows.Count,
            rows.Count(r => r.Status == AttendanceStatus.OnTime),
            rows.Count(r => r.Status == AttendanceStatus.Late),
            rows.Count(r => r.Status == AttendanceStatus.Absent),
            rows.Count(r => r.Status == AttendanceStatus.Excused),
            rows.Count(r => r.Status == AttendanceStatus.PartialAttendance),
            rows.Count(r => r.Status == AttendanceStatus.PendingReview),
            rows.Sum(r => r.ConnectedMinutes),
            rows);
    }
}
