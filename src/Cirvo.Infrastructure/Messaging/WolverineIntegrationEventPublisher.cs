using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common;
using Cirvo.Infrastructure.Persistence.Context;
using Wolverine;
using Wolverine.EntityFrameworkCore;

namespace Cirvo.Infrastructure.Messaging;

/// <summary>
/// ADR-006: publishes integration events through the Wolverine transactional outbox. The envelope is written inside the same
/// database transaction as the aggregate change (the transaction is owned by the TransactionBehavior); <see cref="FlushAsync"/>
/// hands committed envelopes to the broker. Tenant, correlation and user travel as headers.
/// </summary>
internal sealed class WolverineIntegrationEventPublisher(
    IDbContextOutbox<AppDbContext> outbox,
    ITenantContext tenant,
    ICorrelationContext correlation,
    ICurrentUser currentUser) : IIntegrationEventPublisher
{
    public async Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : IIntegrationEvent
    {
        var options = new DeliveryOptions()
            .WithHeader(MessagingHeaders.TenantId, tenant.RequireTenantId().Value.ToString())
            .WithHeader(MessagingHeaders.CorrelationId, correlation.CorrelationId);

        if (currentUser.UserId is { } userId)
        {
            options.WithHeader(MessagingHeaders.UserId, userId.Value.ToString());
        }

        await outbox.PublishAsync(integrationEvent, options);
    }

    public Task FlushAsync(CancellationToken cancellationToken = default) => outbox.FlushOutgoingMessagesAsync();
}
