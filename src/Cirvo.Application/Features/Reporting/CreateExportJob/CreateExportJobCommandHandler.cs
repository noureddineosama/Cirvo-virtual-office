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

internal sealed class CreateExportJobCommandHandler(
    IReportingStore store,
    IExportStorage storage,
    ICurrentUser currentUser,
    ITenantContext tenant,
    TimeProvider clock)
    : ICommandHandler<CreateExportJobCommand, ExportJobDto>
{
    public async Task<Result<ExportJobDto>> Handle(CreateExportJobCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized(ErrorCodes.Auth.Unauthenticated, "Sign in required.");
        }

        var caller = await store.GetMemberByUserIdAsync(userId, cancellationToken);
        if (caller is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Member not found.");
        }

        var allowedResult = await ReportingHelpers.ResolveAllowedMembersAsync(store, currentUser, request.MemberId, cancellationToken);
        if (allowedResult.IsFailure)
        {
            return allowedResult.Error;
        }

        var parametersJson = JsonSerializer.Serialize(new { request.FromUtc, request.ToUtc, TeamId = request.TeamId?.Value, MemberId = request.MemberId?.Value });
        var job = ExportJob.Request(caller.Id, ExportKind.AttendanceCsv, parametersJson);
        job.MarkRunning();

        var rows = await store.QueryAttendanceReportRowsAsync(request.FromUtc, request.ToUtc, request.TeamId, allowedResult.Value, includeOptional: false, cancellationToken);
        var csv = ReportingHelpers.BuildAttendanceCsv(rows);

        var tenantId = tenant.TenantId ?? throw new InvalidOperationException("Tenant not resolved.");
        var now = clock.GetUtcNow();
        var expiresAt = now.AddHours(24);
        var objectKey = await storage.SaveCsvAsync(tenantId, job.Id, csv, cancellationToken);
        job.MarkReady(objectKey, rows.Count, now, expiresAt);

        store.AddExportJob(job);
        await store.SaveChangesAsync(cancellationToken);

        var sig = storage.CreateSignature(tenantId, job.Id, expiresAt);
        var downloadUrl = $"/api/v1/reports/exports/{job.Id.Value}/download?exp={expiresAt.ToUnixTimeSeconds()}&sig={sig}";

        return new ExportJobDto(job.Id.Value, job.Kind, job.Status, job.RowCount, job.CompletedAt, job.ExpiresAt, downloadUrl, job.ErrorCode);
    }
}
