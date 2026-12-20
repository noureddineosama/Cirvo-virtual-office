namespace Cirvo.Application.Common.Interfaces;

/// <summary>
/// Is a feature on for the current tenant? A per-organization override (table <c>tenant_feature_flags</c>) wins over the global
/// default from configuration. Without a resolved tenant only the global default applies.
/// </summary>
public interface IFeatureGate
{
    Task<bool> IsEnabledAsync(string feature, CancellationToken cancellationToken = default);
}
