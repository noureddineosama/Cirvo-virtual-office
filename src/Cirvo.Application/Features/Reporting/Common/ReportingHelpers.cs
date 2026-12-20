using System.Globalization;
using System.Text;
using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Attendance.Services;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Reporting.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Reporting;

internal static class ReportingHelpers
{
    public static async Task<Result<IReadOnlyCollection<MemberId>?>> ResolveAllowedMembersAsync(
        IReportingStore store,
        ICurrentUser currentUser,
        MemberId? requestedMemberId,
        CancellationToken cancellationToken)
    {
        // Org Admins can see all members (or filter to a specific member).
        if (currentUser.HasPermission(Permissions.ReportsSchedule))
        {
            return requestedMemberId is { } mid ? new[] { mid } : null;
        }

        if (currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized(ErrorCodes.Auth.Unauthenticated, "Sign in required.");
        }

        var caller = await store.GetMemberByUserIdAsync(userId, cancellationToken);
        if (caller is null)
        {
            return Array.Empty<MemberId>();
        }

        var allowed = new HashSet<MemberId> { caller.Id };
        if (currentUser.HasPermission(Permissions.ReportsExport))
        {
            // Mentor: own + cohort members only. Never other cohorts.
            foreach (var cohortMemberId in await store.GetMentorCohortMemberIdsAsync(caller.Id, cancellationToken))
            {
                allowed.Add(cohortMemberId);
            }
        }

        if (requestedMemberId is { } filter)
        {
            if (!allowed.Contains(filter))
            {
                return Error.Forbidden(ErrorCodes.Auth.Forbidden, "You do not have access to this member's report.");
            }

            return new[] { filter };
        }

        return allowed;
    }

    public static string BuildAttendanceCsv(IReadOnlyList<AttendanceReportRow> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine("member,team,scheduled_start,first_join,counted_lateness_min,connected_min,disconnects,status");
        foreach (var r in rows)
        {
            sb.Append(EscapeCsv(r.MemberName)).Append(',');
            sb.Append(EscapeCsv(r.TeamName)).Append(',');
            sb.Append(r.ScheduledStartUtc.ToString("O", CultureInfo.InvariantCulture)).Append(',');
            sb.Append(r.FirstJoinUtc?.ToString("O", CultureInfo.InvariantCulture) ?? string.Empty).Append(',');
            sb.Append(r.CountedLatenessMinutes.ToString(CultureInfo.InvariantCulture)).Append(',');
            sb.Append(r.ConnectedMinutes.ToString(CultureInfo.InvariantCulture)).Append(',');
            sb.Append(r.Disconnects.ToString(CultureInfo.InvariantCulture)).Append(',');
            sb.AppendLine(r.Status.ToString());
        }

        return sb.ToString();
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
        {
            return $"\"{value.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";
        }

        return value;
    }
}
