using Cirvo.Application.Common.Models;
using Cirvo.Domain.Enums;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>
/// Evaluates plan features, usage quotas, and trial/subscription read-only state for the current tenant.
/// Seats = active members including mentors; warn at 80%, block new at 100%, never delete data (ADR-011).
/// </summary>
public interface IEntitlementService
{
    Task<bool> CanAsync(string featureKey, CancellationToken cancellationToken = default);

    Task<long?> GetLimitAsync(UsageMeterKey meterKey, CancellationToken cancellationToken = default);

    Task<EntitlementCheckResult> CheckQuotaAsync(UsageMeterKey meterKey, decimal additionalAmount = 1m, CancellationToken cancellationToken = default);

    Task<EntitlementSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default);

    Task RecordUsageAsync(UsageMeterKey meterKey, decimal delta, CancellationToken cancellationToken = default);

    Task SyncAbsoluteUsageAsync(UsageMeterKey meterKey, decimal currentUsed, CancellationToken cancellationToken = default);
}
