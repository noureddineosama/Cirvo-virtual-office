using Cirvo.Domain.Enums;

namespace Cirvo.Application.Common.Models;

/// <summary>Result of evaluating a usage meter against the organization's plan entitlement.</summary>
public sealed record EntitlementCheckResult(
    bool Allowed,
    UsageMeterKey Meter,
    decimal CurrentUsed,
    decimal? Limit,
    decimal ProjectedUsed,
    decimal UtilizationPercent,
    bool IsWarningThresholdReached,
    bool IsReadOnly,
    string? ErrorCode = null,
    string? Message = null);
