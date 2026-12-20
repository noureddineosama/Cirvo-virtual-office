using System.Collections.Concurrent;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common;
using Microsoft.Extensions.DependencyInjection;

namespace Cirvo.Infrastructure.Dispatching;

/// <summary>Dispatches domain events in-process, inside the unit-of-work transaction.</summary>
internal sealed class DomainEventDispatcher(IServiceProvider serviceProvider) : IDomainEventDispatcher
{
    private static readonly ConcurrentDictionary<Type, Func<IServiceProvider, IDomainEvent, CancellationToken, Task>> Invokers = new();

    public async Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken)
    {
        foreach (var domainEvent in domainEvents)
        {
            var invoker = Invokers.GetOrAdd(domainEvent.GetType(), static eventType =>
            {
                var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(eventType);
                var handle = handlerType.GetMethod(nameof(IDomainEventHandler<IDomainEvent>.Handle))!;
                return async (sp, e, ct) =>
                {
                    foreach (var handler in sp.GetServices(handlerType))
                    {
                        await (Task)handle.Invoke(handler, [e, ct])!;
                    }
                };
            });

            await invoker(serviceProvider, domainEvent, cancellationToken);
        }
    }
}
