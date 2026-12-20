using Cirvo.Domain.Enums;

namespace Cirvo.Application.Common.Models;

public sealed record EntitlementMeterSnapshot(
    UsageMeterKey Key,
    decimal Used,
    decimal? Limit,
    decimal UtilizationPercent,
    bool WarningReached,
    bool LimitReached);

public sealed record EntitlementSnapshot(
    string PlanCode,
    string PlanName,
    SubscriptionStatus SubscriptionStatus,
    bool IsReadOnly,
    DateTimeOffset? TrialEndsAt,
    IReadOnlyDictionary<string, bool> FeatureFlags,
    IReadOnlyList<EntitlementMeterSnapshot> Meters);
