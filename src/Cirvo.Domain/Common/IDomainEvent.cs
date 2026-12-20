namespace Cirvo.Domain.Common;

/// <summary>In-process event raised by an aggregate; dispatched inside the same transaction.</summary>
public interface IDomainEvent
{
    Guid EventId { get; }

    DateTimeOffset OccurredOn { get; }
}
