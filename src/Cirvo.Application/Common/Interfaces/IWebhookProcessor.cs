using Cirvo.Domain.Platform.Entities;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>Handles the events of one provider. Must be idempotent and must not assume ordering relative to other events.</summary>
public interface IWebhookProcessor
{
    string Provider { get; }

    Task ProcessAsync(WebhookEvent webhookEvent, CancellationToken cancellationToken);
}
