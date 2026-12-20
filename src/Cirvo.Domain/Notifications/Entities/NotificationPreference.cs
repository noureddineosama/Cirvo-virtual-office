using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Notifications.Entities;

public sealed class NotificationPreference : TenantEntity<NotificationPreferenceId>
{
    private NotificationPreference()
    {
    }

    public UserId UserId { get; private set; }

    public NotificationType Type { get; private set; }

    public bool InApp { get; private set; } = true;

    public bool Sms { get; private set; }

    public bool Email { get; private set; }

    public static NotificationPreference For(UserId userId, NotificationType type) => new() { Id = NotificationPreferenceId.New(), UserId = userId, Type = type };

    public void Update(bool inApp, bool sms, bool email)
    {
        InApp = inApp;
        Sms = sms;
        Email = email;
    }
}
