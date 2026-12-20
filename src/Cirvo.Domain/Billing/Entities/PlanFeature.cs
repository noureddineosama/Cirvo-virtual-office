using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Billing.Entities;

/// <summary>One entitlement of a plan, e.g. <c>max_members=15</c>, <c>csv_export=true</c>, <c>report_granularity=daily</c>.</summary>
public sealed class PlanFeature : GlobalEntity<PlanFeatureId>
{
    private PlanFeature()
    {
    }

    public Plan? Plan { get; private set; }

    public PlanId PlanId { get; private set; }

    public string FeatureKey { get; private set; } = string.Empty;

    public long? LimitValue { get; private set; }

    public bool? Enabled { get; private set; }

    public string? TextValue { get; private set; }

    public static PlanFeature Limit(PlanId planId, string key, long? limit) => new() { Id = PlanFeatureId.New(), PlanId = planId, FeatureKey = Guard.AgainstNullOrWhiteSpace(key), LimitValue = limit };

    public static PlanFeature Flag(PlanId planId, string key, bool enabled) => new() { Id = PlanFeatureId.New(), PlanId = planId, FeatureKey = Guard.AgainstNullOrWhiteSpace(key), Enabled = enabled };
}
