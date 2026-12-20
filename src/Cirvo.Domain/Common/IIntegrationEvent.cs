namespace Cirvo.Domain.Common;

/// <summary>
/// Cross-module / external event published through the transactional outbox.
/// Lives in a module's *.Contracts project; versioned, additive-only (ADR-006).
/// </summary>
public interface IIntegrationEvent
{
    Guid EventId { get; }

    DateTimeOffset OccurredOn { get; }
}
