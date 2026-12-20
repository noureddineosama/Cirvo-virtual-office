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

internal sealed class GetStudentDashboardQueryHandler(
    IReportingStore store,
    ICurrentUser currentUser,
    TimeProvider clock)
    : IQueryHandler<GetStudentDashboardQuery, StudentDashboardDto>
{
    public async Task<Result<StudentDashboardDto>> Handle(GetStudentDashboardQuery request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized(ErrorCodes.Auth.Unauthenticated, "Sign in required.");
        }

        var member = await store.GetMemberByUserIdAsync(userId, cancellationToken);
        if (member is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Member not found.");
        }

        var now = clock.GetUtcNow();
        var from = request.FromUtc ?? now.AddDays(-30);
        var to = request.ToUtc ?? now.AddDays(1);
        var policy = await store.GetLatestAttendancePolicyAsync(cancellationToken);
        var minPercent = policy?.MinAttendancePercent ?? 80;

        var allRows = await store.QueryAttendanceReportRowsAsync(from, to, null, [member.Id], includeOptional: true, cancellationToken);
        var required = allRows.Where(r => r.CountsTowardAttendance).ToList();
        var optional = allRows.Where(r => !r.CountsTowardAttendance).ToList();

        var scheduled = required.Count;
        var attended = required.Count(r => r.Status is AttendanceStatus.OnTime or AttendanceStatus.Late or AttendanceStatus.PartialAttendance or AttendanceStatus.Excused);
        var hasPending = required.Any(r => r.Status == AttendanceStatus.PendingReview);
        var pct = scheduled == 0 ? 100m : Math.Round((decimal)attended * 100m / scheduled, 2);
        var standing = AttendanceCalculator.ComputeStanding(pct, minPercent, hasPending);
        var totalLateness = required.Sum(r => r.CountedLatenessMinutes);
        var avgLateness = required.Count == 0 ? 0m : Math.Round((decimal)totalLateness / required.Count, 2);
        var connectedHours = Math.Round((decimal)required.Sum(r => r.ConnectedMinutes) / 60m, 2);
        var optionalAttended = optional.Count(r => r.Status is AttendanceStatus.OnTime or AttendanceStatus.Late or AttendanceStatus.PartialAttendance);

        return new StudentDashboardDto(
            pct,
            minPercent,
            pct >= minPercent,
            standing,
            totalLateness,
            avgLateness,
            connectedHours,
            scheduled,
            attended,
            optionalAttended);
    }
}
