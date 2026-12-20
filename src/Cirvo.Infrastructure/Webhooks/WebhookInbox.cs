using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Infrastructure.Jobs;

namespace Cirvo.Infrastructure.Webhooks;

/// <summary>
/// Stores an incoming provider webhook once (deduplicated by provider + external event id), then hands processing to a
/// background job so the HTTP caller gets an immediate acknowledgement.
/// </summary>
internal sealed class WebhookInbox(IWebhookStore store, IBackgroundJobs jobs, TimeProvider timeProvider) : IWebhookInbox
{
    public async Task<WebhookAcceptance> AcceptAsync(
        string provider, string externalEventId, string eventType, string payloadJson, CancellationToken cancellationToken = default)
    {
        var webhookEvent = WebhookEvent.Receive(provider, externalEventId, eventType, payloadJson, timeProvider.GetUtcNow());
        if (!await store.TryAddAsync(webhookEvent, cancellationToken))
        {
            return WebhookAcceptance.Duplicate;
        }

        jobs.Enqueue((WebhookProcessingJob job) => job.ProcessAsync(webhookEvent.Id.Value), JobQueues.Critical);
        return WebhookAcceptance.Accepted;
    }
}
