using Cirvo.Domain.Common;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>
/// Application-facing port for integration events (ADR-006). The Infrastructure implementation
/// enlists the message in the same database transaction as the aggregate change (transactional outbox).
/// </summary>
public interface IIntegrationEventPublisher
{
    Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : IIntegrationEvent;

    /// <summary>Hands the events stored by <see cref="PublishAsync{TEvent}"/> to the broker. Call only AFTER the transaction committed.</summary>
    Task FlushAsync(CancellationToken cancellationToken = default);
}
