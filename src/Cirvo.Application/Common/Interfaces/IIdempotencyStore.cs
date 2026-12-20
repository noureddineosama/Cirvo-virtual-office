namespace Cirvo.Application.Common.Interfaces;

/// <summary>Stores replayable results of idempotent commands, keyed by tenant + Idempotency-Key + request type.</summary>
public interface IIdempotencyStore
{
    Task<string?> TryGetAsync(string key, string requestName, CancellationToken cancellationToken);

    Task SaveAsync(string key, string requestName, string responseJson, CancellationToken cancellationToken);
}
