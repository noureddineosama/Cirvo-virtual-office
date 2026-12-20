using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Cirvo.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.FeatureManagement;

namespace Cirvo.Infrastructure.FeatureFlags;

/// <summary>Per-tenant override (cached, key <c>t:{tenant}:ff:{name}</c>) over the configuration default.</summary>
internal sealed class FeatureGate(IFeatureManager features, ITenantContext tenant, AppDbContext db, HybridCache cache) : IFeatureGate
{
    private static readonly HybridCacheEntryOptions CacheOptions = new() { Expiration = TimeSpan.FromMinutes(1), LocalCacheExpiration = TimeSpan.FromMinutes(1) };

    public async Task<bool> IsEnabledAsync(string feature, CancellationToken cancellationToken = default)
    {
        if (tenant.TenantId is { } tenantId)
        {
            var overrideValue = await cache.GetOrCreateAsync(
                TenantKeys.For(tenantId, $"ff:{feature}"),
                async ct => await ReadOverrideAsync(feature, ct),
                CacheOptions,
                cancellationToken: cancellationToken);

            if (overrideValue != OverrideState.None)
            {
                return overrideValue == OverrideState.On;
            }
        }

        return await features.IsEnabledAsync(feature, cancellationToken);
    }

    private async Task<OverrideState> ReadOverrideAsync(string feature, CancellationToken cancellationToken)
    {
        // Row-level security needs the tenant setting, which is applied when a transaction starts; join the request's one if present.
        var enabled = await db.ExecuteInTransactionAsync(
            async ct => await db.Set<TenantFeatureFlag>().AsNoTracking()
                .Where(f => f.Key == feature)
                .Select(f => (bool?)f.Enabled)
                .FirstOrDefaultAsync(ct),
            commitWhen: null,
            cancellationToken);

        return enabled switch { true => OverrideState.On, false => OverrideState.Off, _ => OverrideState.None };
    }

    // The cache stores a plain int: HybridCache serializes values and a nullable bool would be ambiguous.
    private enum OverrideState
    {
        None = 0,
        On = 1,
        Off = 2,
    }
}
