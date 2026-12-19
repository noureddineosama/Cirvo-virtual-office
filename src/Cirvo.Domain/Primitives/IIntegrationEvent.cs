namespace Cirvo.Domain.Primitives;

/// <summary>
/// Cross-module / external event published through the transactional outbox.
/// Lives in a module's *.Contracts project; versioned, additive-only (ADR-006).
/// </summary>
public interface IIntegrationEvent
{
    Guid EventId { get; }

    DateTimeOffset OccurredOn { get; }
}

public abstract record IntegrationEvent : IIntegrationEvent
{
    public Guid EventId { get; init; } = Guid.CreateVersion7();

    public DateTimeOffset OccurredOn { get; init; } = DateTimeOffset.UtcNow;
}
