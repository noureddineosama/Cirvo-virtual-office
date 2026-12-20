using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Notifications.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Cirvo.Infrastructure.Repositories;

public sealed class EfNotificationStore(AppDbContext db) : INotificationStore
{
    public async Task<IReadOnlyList<Notification>> ListForUserAsync(UserId userId, DateTimeOffset? sinceUtc, int limit, CancellationToken cancellationToken = default)
    {
        var query = db.Set<Notification>().Where(n => n.RecipientUserId == userId);
        if (sinceUtc is { } since)
        {
            query = query.Where(n => n.CreatedAt > since);
        }

        return await query.OrderByDescending(n => n.CreatedAt).Take(Math.Clamp(limit, 1, 100)).ToListAsync(cancellationToken);
    }

    public Task<int> CountUnreadAsync(UserId userId, CancellationToken cancellationToken = default) =>
        db.Set<Notification>().CountAsync(n => n.RecipientUserId == userId && n.ReadAt == null, cancellationToken);

    public Task<Notification?> FindByIdAsync(NotificationId id, UserId userId, CancellationToken cancellationToken = default) =>
        db.Set<Notification>().FirstOrDefaultAsync(n => n.Id == id && n.RecipientUserId == userId, cancellationToken);

    public async Task MarkAllReadAsync(UserId userId, DateTimeOffset nowUtc, CancellationToken cancellationToken = default)
    {
        var unread = await db.Set<Notification>()
            .Where(n => n.RecipientUserId == userId && n.ReadAt == null)
            .ToListAsync(cancellationToken);

        foreach (var n in unread)
        {
            n.MarkRead(nowUtc);
        }
    }

    public async Task<IReadOnlyList<NotificationPreference>> ListPreferencesAsync(UserId userId, CancellationToken cancellationToken = default) =>
        await db.Set<NotificationPreference>()
            .Where(p => p.UserId == userId)
            .OrderBy(p => p.Type)
            .ToListAsync(cancellationToken);

    public Task<NotificationPreference?> FindPreferenceAsync(UserId userId, NotificationType type, CancellationToken cancellationToken = default) =>
        db.Set<NotificationPreference>().FirstOrDefaultAsync(p => p.UserId == userId && p.Type == type, cancellationToken);

    public void AddPreference(NotificationPreference preference) => db.Set<NotificationPreference>().Add(preference);

    public async Task<IReadOnlyList<NotificationDelivery>> ListDeliveriesAsync(UserId? userFilter, int limit, CancellationToken cancellationToken = default)
    {
        var query = db.Set<NotificationDelivery>().AsQueryable();
        if (userFilter is { } uid)
        {
            var notifIds = await db.Set<Notification>()
                .Where(n => n.RecipientUserId == uid)
                .Select(n => n.Id)
                .ToListAsync(cancellationToken);
            query = query.Where(d => d.NotificationId != null && notifIds.Contains(d.NotificationId.Value));
        }

        return await query.OrderByDescending(d => d.CreatedAt).Take(Math.Clamp(limit, 1, 200)).ToListAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => db.SaveChangesAsync(cancellationToken);
}
