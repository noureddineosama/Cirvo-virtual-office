using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Tenancy.Entities;

/// <summary>Per-organization override of a feature flag (messaging, two_factor, billing_gateway, google_calendar).</summary>
public sealed class TenantFeatureFlag : TenantEntity<TenantFeatureFlagId>
{
    private TenantFeatureFlag()
    {
    }

    public string Key { get; private set; } = string.Empty;

    public bool Enabled { get; private set; }

    public static TenantFeatureFlag Set(string key, bool enabled) => new()
    {
        Id = TenantFeatureFlagId.New(),
        Key = Guard.AgainstNullOrWhiteSpace(key),
        Enabled = enabled,
    };
}
