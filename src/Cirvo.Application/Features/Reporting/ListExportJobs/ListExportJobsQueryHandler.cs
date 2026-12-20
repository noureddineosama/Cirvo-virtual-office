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

internal sealed class ListExportJobsQueryHandler(IReportingStore store, IExportStorage storage, ICurrentUser currentUser, ITenantContext tenant)
    : IQueryHandler<ListExportJobsQuery, IReadOnlyList<ExportJobDto>>
{
    public async Task<Result<IReadOnlyList<ExportJobDto>>> Handle(ListExportJobsQuery request, CancellationToken cancellationToken)
    {
        MemberId? filter = null;
        if (!currentUser.HasPermission(Permissions.ReportsSchedule) && currentUser.UserId is { } uid)
        {
            var caller = await store.GetMemberByUserIdAsync(uid, cancellationToken);
            filter = caller?.Id;
        }

        var tenantId = tenant.TenantId ?? throw new InvalidOperationException("Tenant not resolved.");
        var jobs = await store.ListExportJobsAsync(filter, cancellationToken);
        return jobs.Select(j =>
        {
            string? url = null;
            if (j.Status == ExportStatus.Ready && j.ExpiresAt is { } exp)
            {
                var sig = storage.CreateSignature(tenantId, j.Id, exp);
                url = $"/api/v1/reports/exports/{j.Id.Value}/download?exp={exp.ToUnixTimeSeconds()}&sig={sig}";
            }

            return new ExportJobDto(j.Id.Value, j.Kind, j.Status, j.RowCount, j.CompletedAt, j.ExpiresAt, url, j.ErrorCode);
        }).ToList();
    }
}
