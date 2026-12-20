using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Platform.Entities;

/// <summary>
/// Inbox for external webhooks (LiveKit, Stripe, Google): the verified raw event is persisted FIRST, deduplicated by
/// (provider, external event id), and processed asynchronously and idempotently, so duplicates and out-of-order delivery are safe.
/// </summary>
public sealed class WebhookEvent : GlobalEntity<WebhookEventId>
{
    private WebhookEvent()
    {
    }

    public string Provider { get; private set; } = string.Empty;

    public string ExternalEventId { get; private set; } = string.Empty;

    public string EventType { get; private set; } = string.Empty;

    /// <summary>Resolved only from a verified provider reference (e.g. customer id), never from an unverified payload field.</summary>
    public OrganizationId? OrganizationId { get; private set; }

    public WebhookStatus Status { get; private set; }

    public string PayloadJson { get; private set; } = "{}";

    public DateTimeOffset ReceivedAt { get; private set; }

    public DateTimeOffset? ProcessedAt { get; private set; }

    public int Attempts { get; private set; }

    public string? LastError { get; private set; }

    public static WebhookEvent Receive(string provider, string externalEventId, string eventType, string payloadJson, DateTimeOffset now) => new()
    {
        Id = WebhookEventId.New(),
        Provider = Guard.AgainstNullOrWhiteSpace(provider),
        ExternalEventId = Guard.AgainstNullOrWhiteSpace(externalEventId),
        EventType = Guard.AgainstNullOrWhiteSpace(eventType),
        PayloadJson = payloadJson,
        Status = WebhookStatus.Received,
        ReceivedAt = now,
    };

    public void MarkProcessed(DateTimeOffset now)
    {
        Status = WebhookStatus.Processed;
        ProcessedAt = now;
        LastError = null;
    }

    public void MarkIgnored(DateTimeOffset now)
    {
        Status = WebhookStatus.Ignored;
        ProcessedAt = now;
    }

    public void MarkFailed(string error)
    {
        Status = WebhookStatus.Failed;
        Attempts++;
        LastError = error.Length > 1000 ? error[..1000] : error;
    }

    public void Retry() => Status = WebhookStatus.Received;
}
