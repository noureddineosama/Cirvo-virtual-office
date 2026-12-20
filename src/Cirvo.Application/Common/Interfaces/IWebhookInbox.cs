using Cirvo.Application.Common.Models;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>
/// Entry point for webhook controllers (LiveKit, Stripe, Google) AFTER the signature was verified. The raw event is stored
/// first, deduplicated on (provider, external event id), then processed by a background job: idempotent and tolerant of
/// duplicates, retries and out-of-order delivery (ADR-006).
/// </summary>
public interface IWebhookInbox
{
    Task<WebhookAcceptance> AcceptAsync(string provider, string externalEventId, string eventType, string payloadJson, CancellationToken cancellationToken = default);
}
