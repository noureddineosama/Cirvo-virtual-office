using Cirvo.Application.Common.Attributes;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;

namespace Cirvo.Infrastructure.Jobs;

/// <summary>Platform job (no tenant): loads a stored event and hands it to the provider's processor.</summary>
[PlatformJob]
public sealed class WebhookProcessingJob(IWebhookStore store, IEnumerable<IWebhookProcessor> processors, IBackgroundJobs jobs, TimeProvider timeProvider)
{
    private static readonly TimeSpan PendingGrace = TimeSpan.FromMinutes(1);

    public async Task ProcessAsync(Guid webhookEventId)
    {
        var webhookEvent = await store.FindAsync(webhookEventId, CancellationToken.None);
        if (webhookEvent is null || webhookEvent.Status is WebhookStatus.Processed or WebhookStatus.Ignored)
        {
            return; // already handled: a duplicate job is a no-op
        }

        var processor = processors.FirstOrDefault(p => string.Equals(p.Provider, webhookEvent.Provider, StringComparison.OrdinalIgnoreCase));
        if (processor is null)
        {
            webhookEvent.MarkIgnored(timeProvider.GetUtcNow());
            await store.SaveAsync(CancellationToken.None);
            return;
        }

        try
        {
            await processor.ProcessAsync(webhookEvent, CancellationToken.None);
            webhookEvent.MarkProcessed(timeProvider.GetUtcNow());
            await store.SaveAsync(CancellationToken.None);
        }
        catch (Exception exception)
        {
            webhookEvent.MarkFailed(exception.Message);
            await store.SaveAsync(CancellationToken.None);
            throw; // let the job retry policy back off and eventually mark the job Failed
        }
    }

    /// <summary>Recurring safety net: events stored but never processed (lost enqueue, crash) are enqueued again.</summary>
    public async Task RetryPendingAsync()
    {
        var cutoff = timeProvider.GetUtcNow() - PendingGrace;
        foreach (var id in await store.ListUnprocessedAsync(cutoff, take: 100, CancellationToken.None))
        {
            jobs.Enqueue<WebhookProcessingJob>(j => j.ProcessAsync(id), JobQueues.Critical);
        }
    }
}
