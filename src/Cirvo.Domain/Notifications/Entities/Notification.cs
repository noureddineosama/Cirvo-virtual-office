using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Notifications.Entities;

/// <summary>In-app notification (the bell).</summary>
public sealed class Notification : TenantEntity<NotificationId>
{
    private Notification()
    {
    }

    private readonly List<NotificationDelivery> _deliveries = [];

    public IReadOnlyCollection<NotificationDelivery> Deliveries => _deliveries;

    public UserId RecipientUserId { get; private set; }

    public NotificationType Type { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string? Body { get; private set; }

    public string? DataJson { get; private set; }

    public DateTimeOffset? ReadAt { get; private set; }

    public static Notification Create(UserId recipient, NotificationType type, string title, string? body, string? dataJson) => new()
    {
        Id = NotificationId.New(),
        RecipientUserId = recipient,
        Type = type,
        Title = Guard.AgainstNullOrWhiteSpace(title),
        Body = body,
        DataJson = dataJson,
    };

    public void MarkRead(DateTimeOffset readAt) => ReadAt ??= readAt;
}
