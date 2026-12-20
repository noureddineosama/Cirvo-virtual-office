using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Pings.Events;

namespace Cirvo.Application.Features.Pings;

/// <summary>Domain event → integration event through the transactional outbox (same transaction as the insert).</summary>
internal sealed class PublishPingRecorded(IIntegrationEventPublisher publisher, ITenantContext tenant)
    : IDomainEventHandler<PingRecorded>
{
    public Task Handle(PingRecorded domainEvent, CancellationToken cancellationToken) =>
        publisher.PublishAsync(
            new PingRecordedIntegrationEvent(domainEvent.PingId.Value, tenant.RequireTenantId().Value, domainEvent.Message),
            cancellationToken);
}
