using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Common.Interfaces;

public interface IExportStorage
{
    Task<string> SaveCsvAsync(TenantId tenantId, ExportJobId jobId, string csvContent, CancellationToken cancellationToken = default);

    Task<string?> ReadCsvAsync(string objectKey, CancellationToken cancellationToken = default);

    string CreateSignature(TenantId tenantId, ExportJobId jobId, DateTimeOffset expiresAt);

    bool ValidateSignature(TenantId tenantId, ExportJobId jobId, DateTimeOffset expiresAt, string signature);
}
