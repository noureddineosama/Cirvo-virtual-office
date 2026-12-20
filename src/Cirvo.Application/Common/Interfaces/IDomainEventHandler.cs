namespace Cirvo.Application.Common.Interfaces;

public interface IDomainEventHandler<in TEvent>
    where TEvent : Cirvo.Domain.Common.IDomainEvent
{
    Task Handle(TEvent domainEvent, CancellationToken cancellationToken);
}
