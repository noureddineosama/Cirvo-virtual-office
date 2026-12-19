using Cirvo.Domain.Primitives;

namespace Cirvo.Application.Integration;

/// <summary>
/// Application-facing port for integration events (ADR-006). The Infrastructure implementation
/// enlists the message in the same database transaction as the aggregate change (transactional outbox).
/// </summary>
public interface IIntegrationEventPublisher
{
    Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : IIntegrationEvent;
}

/// <summary>Stores replayable results of idempotent commands, keyed by tenant + Idempotency-Key + request type.</summary>
public interface IIdempotencyStore
{
    Task<string?> TryGetAsync(string key, string requestName, CancellationToken cancellationToken);

    Task SaveAsync(string key, string requestName, string responseJson, CancellationToken cancellationToken);
}
