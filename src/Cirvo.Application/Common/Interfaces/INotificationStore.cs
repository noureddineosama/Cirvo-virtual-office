using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Notifications.Entities;

namespace Cirvo.Application.Common.Interfaces;

public interface INotificationStore
{
    Task<IReadOnlyList<Notification>> ListForUserAsync(UserId userId, DateTimeOffset? sinceUtc, int limit, CancellationToken cancellationToken = default);

    Task<int> CountUnreadAsync(UserId userId, CancellationToken cancellationToken = default);

    Task<Notification?> FindByIdAsync(NotificationId id, UserId userId, CancellationToken cancellationToken = default);

    Task MarkAllReadAsync(UserId userId, DateTimeOffset nowUtc, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<NotificationPreference>> ListPreferencesAsync(UserId userId, CancellationToken cancellationToken = default);

    Task<NotificationPreference?> FindPreferenceAsync(UserId userId, NotificationType type, CancellationToken cancellationToken = default);

    void AddPreference(NotificationPreference preference);

    Task<IReadOnlyList<NotificationDelivery>> ListDeliveriesAsync(UserId? userFilter, int limit, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
