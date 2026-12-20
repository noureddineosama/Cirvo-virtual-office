using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Reporting.Entities;

/// <summary>Async export (CSV/XLSX). The file expires after 24 h and is reachable only through a signed link.</summary>
public sealed class ExportJob : TenantEntity<ExportJobId>
{
    private ExportJob()
    {
    }

    public MemberId RequestedByMemberId { get; private set; }

    public ExportKind Kind { get; private set; }

    public string ParametersJson { get; private set; } = "{}";

    public ExportStatus Status { get; private set; }

    public string? ObjectKey { get; private set; }

    public int? RowCount { get; private set; }

    public DateTimeOffset? CompletedAt { get; private set; }

    public DateTimeOffset? ExpiresAt { get; private set; }

    public string? ErrorCode { get; private set; }

    public static ExportJob Request(MemberId requestedBy, ExportKind kind, string parametersJson) => new()
    {
        Id = ExportJobId.New(),
        RequestedByMemberId = requestedBy,
        Kind = kind,
        ParametersJson = parametersJson,
        Status = ExportStatus.Queued,
    };

    public void MarkRunning() => Status = ExportStatus.Running;

    public void MarkReady(string objectKey, int rowCount, DateTimeOffset completedAt, DateTimeOffset expiresAt)
    {
        Status = ExportStatus.Ready;
        ObjectKey = objectKey;
        RowCount = rowCount;
        CompletedAt = completedAt;
        ExpiresAt = expiresAt;
    }

    public void MarkFailed(string errorCode, DateTimeOffset completedAt)
    {
        Status = ExportStatus.Failed;
        ErrorCode = errorCode;
        CompletedAt = completedAt;
    }

    public void MarkExpired() => Status = ExportStatus.Expired;
}
