using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Notifications.Entities;

/// <summary>Delivery log (SMS/email/in-app) with provider id and cost; kept 90 days.</summary>
public sealed class NotificationDelivery : TenantEntity<NotificationDeliveryId>
{
    private NotificationDelivery()
    {
    }

    public Notification? Notification { get; private set; }

    public NotificationId? NotificationId { get; private set; }

    public NotificationChannel Channel { get; private set; }

    public string Destination { get; private set; } = string.Empty;

    public string TemplateKey { get; private set; } = string.Empty;

    public DeliveryStatus Status { get; private set; }

    public string? Provider { get; private set; }

    public string? ProviderMessageId { get; private set; }

    public long CostMinor { get; private set; }

    public string? CostCurrency { get; private set; }

    public int AttemptCount { get; private set; }

    public string? ErrorCode { get; private set; }

    public DateTimeOffset? SentAt { get; private set; }

    public static NotificationDelivery Queue(NotificationId? notificationId, NotificationChannel channel, string destination, string templateKey) => new()
    {
        Id = NotificationDeliveryId.New(),
        NotificationId = notificationId,
        Channel = channel,
        Destination = Guard.AgainstNullOrWhiteSpace(destination),
        TemplateKey = Guard.AgainstNullOrWhiteSpace(templateKey),
        Status = DeliveryStatus.Queued,
    };

    public void MarkSent(string provider, string? providerMessageId, DateTimeOffset sentAt, long costMinor = 0, string? costCurrency = null)
    {
        AttemptCount++;
        Status = DeliveryStatus.Sent;
        Provider = provider;
        ProviderMessageId = providerMessageId;
        SentAt = sentAt;
        CostMinor = costMinor;
        CostCurrency = costCurrency;
        ErrorCode = null;
    }

    public void MarkDelivered() => Status = DeliveryStatus.Delivered;

    public void MarkFailed(string errorCode)
    {
        AttemptCount++;
        Status = DeliveryStatus.Failed;
        ErrorCode = errorCode;
    }
}
