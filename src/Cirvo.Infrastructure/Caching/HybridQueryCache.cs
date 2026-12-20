using Cirvo.Application.Common.Interfaces;
using Microsoft.Extensions.Caching.Hybrid;

namespace Cirvo.Infrastructure.Caching;

/// <summary>L1 (memory) + L2 (Redis) implementation of <see cref="IQueryCache"/> on top of <see cref="HybridCache"/>.</summary>
internal sealed class HybridQueryCache(HybridCache cache) : IQueryCache
{
    public ValueTask<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, ValueTask<T>> factory, TimeSpan expiration, CancellationToken cancellationToken) =>
        cache.GetOrCreateAsync(
            key,
            factory,
            new HybridCacheEntryOptions { Expiration = expiration, LocalCacheExpiration = expiration },
            cancellationToken: cancellationToken);

    public ValueTask RemoveAsync(string key, CancellationToken cancellationToken) =>
        cache.RemoveAsync(key, cancellationToken);
}
