namespace Cirvo.Application.Common.Interfaces;

/// <summary>Port for the tenant-keyed query cache so the application layer does not depend on a cache library.</summary>
public interface IQueryCache
{
    ValueTask<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, ValueTask<T>> factory, TimeSpan expiration, CancellationToken cancellationToken);

    ValueTask RemoveAsync(string key, CancellationToken cancellationToken);
}
