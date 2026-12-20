namespace Cirvo.Application.Common.Interfaces;

public interface IDomainEventDispatcher
{
    Task DispatchAsync(IEnumerable<Cirvo.Domain.Common.IDomainEvent> domainEvents, CancellationToken cancellationToken);
}
