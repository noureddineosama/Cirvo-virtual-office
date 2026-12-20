using Cirvo.Domain.Platform.Entities;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>Persistence port for the inbox (implemented in Infrastructure).</summary>
public interface IWebhookStore
{
    /// <summary>Inserts the event; returns false when (provider, external id) already exists.</summary>
    Task<bool> TryAddAsync(WebhookEvent webhookEvent, CancellationToken cancellationToken);

    Task<WebhookEvent?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task SaveAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListUnprocessedAsync(DateTimeOffset receivedBefore, int take, CancellationToken cancellationToken);
}
