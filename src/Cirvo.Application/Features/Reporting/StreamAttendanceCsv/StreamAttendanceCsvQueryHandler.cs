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

internal sealed class StreamAttendanceCsvQueryHandler(IReportingStore store, ICurrentUser currentUser, TimeProvider clock)
    : IQueryHandler<StreamAttendanceCsvQuery, CsvExportPayload>
{
    public async Task<Result<CsvExportPayload>> Handle(StreamAttendanceCsvQuery request, CancellationToken cancellationToken)
    {
        var allowedResult = await ReportingHelpers.ResolveAllowedMembersAsync(store, currentUser, request.MemberId, cancellationToken);
        if (allowedResult.IsFailure)
        {
            return allowedResult.Error;
        }

        if (request.TeamId is { } tid && !currentUser.HasPermission(Permissions.ReportsSchedule) && currentUser.UserId is { } uid)
        {
            var caller = await store.GetMemberByUserIdAsync(uid, cancellationToken);
            if (caller is not null)
            {
                var mentorTeams = await store.GetMentorTeamIdsAsync(caller.Id, cancellationToken);
                if (!mentorTeams.Contains(tid))
                {
                    return Error.Forbidden(ErrorCodes.Auth.Forbidden, "You cannot export another cohort.");
                }
            }
        }

        var rows = await store.QueryAttendanceReportRowsAsync(
            request.FromUtc,
            request.ToUtc,
            request.TeamId,
            allowedResult.Value,
            includeOptional: false,
            cancellationToken);

        var csv = ReportingHelpers.BuildAttendanceCsv(rows);
        var fileName = $"attendance-{clock.GetUtcNow():yyyyMMdd-HHmmss}.csv";
        return new CsvExportPayload(fileName, csv, rows.Count);
    }
}
