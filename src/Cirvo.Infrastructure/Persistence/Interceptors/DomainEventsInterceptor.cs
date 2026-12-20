using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Cirvo.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Dispatches domain events raised by aggregates in-process, before the changes are saved, so handlers take part in
/// the same transaction. Handlers that raise further events are drained in a bounded loop.
/// </summary>
public sealed class DomainEventsInterceptor(IDomainEventDispatcher dispatcher) : SaveChangesInterceptor
{
    private const int MaxDepth = 10;

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is { } context)
        {
            for (var depth = 0; depth < MaxDepth; depth++)
            {
                var events = Drain(context.ChangeTracker);
                if (events.Count == 0)
                {
                    break;
                }

                await dispatcher.DispatchAsync(events, cancellationToken);
            }
        }

        return result;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result) =>
        SavingChangesAsync(eventData, result).AsTask().GetAwaiter().GetResult();

    private static List<IDomainEvent> Drain(ChangeTracker tracker)
    {
        var aggregates = tracker.Entries<IHasDomainEvents>().Select(e => e.Entity).Where(a => a.DomainEvents.Count > 0).ToList();
        var events = aggregates.SelectMany(a => a.DomainEvents).ToList();
        aggregates.ForEach(a => a.ClearDomainEvents());
        return events;
    }
}
