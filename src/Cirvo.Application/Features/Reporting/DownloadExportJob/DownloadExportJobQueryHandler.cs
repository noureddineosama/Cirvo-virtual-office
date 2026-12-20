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

internal sealed class DownloadExportJobQueryHandler(
    IReportingStore store,
    IExportStorage storage,
    ITenantContext tenant,
    TimeProvider clock)
    : IQueryHandler<DownloadExportJobQuery, CsvExportPayload>
{
    public async Task<Result<CsvExportPayload>> Handle(DownloadExportJobQuery request, CancellationToken cancellationToken)
    {
        var job = await store.FindExportJobByIdAsync(request.ExportJobId, cancellationToken);
        if (job is null || job.ObjectKey is null)
        {
            return Error.NotFound(ErrorCodes.Reporting.ExportNotFound, "Export job not found.");
        }

        var tenantId = tenant.TenantId ?? throw new InvalidOperationException("Tenant not resolved.");
        var expiresAt = DateTimeOffset.FromUnixTimeSeconds(request.ExpiresUnixSeconds);
        if (!storage.ValidateSignature(tenantId, job.Id, expiresAt, request.Signature))
        {
            return Error.Forbidden(ErrorCodes.Reporting.ExportSignatureInvalid, "Invalid export signature.");
        }

        if (clock.GetUtcNow() > expiresAt || (job.ExpiresAt is { } jobExp && clock.GetUtcNow() > jobExp))
        {
            return Error.Conflict(ErrorCodes.Reporting.ExportExpired, "Export link has expired.");
        }

        var csv = await storage.ReadCsvAsync(job.ObjectKey, cancellationToken);
        if (csv is null)
        {
            return Error.NotFound(ErrorCodes.Reporting.ExportNotFound, "Export file not found.");
        }

        return new CsvExportPayload($"export-{job.Id.Value:N}.csv", csv, job.RowCount ?? 0);
    }
}
