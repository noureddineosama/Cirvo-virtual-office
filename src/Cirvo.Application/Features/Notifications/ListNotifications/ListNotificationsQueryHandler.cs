using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Notifications.Entities;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Notifications;

internal sealed class ListNotificationsQueryHandler(INotificationStore store, ICurrentUser currentUser)
    : IQueryHandler<ListNotificationsQuery, NotificationFeedDto>
{
    public async Task<Result<NotificationFeedDto>> Handle(ListNotificationsQuery request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized(ErrorCodes.Auth.Unauthenticated, "Sign in required.");
        }

        var items = await store.ListForUserAsync(userId, request.SinceUtc, request.Limit, cancellationToken);
        var unread = await store.CountUnreadAsync(userId, cancellationToken);

        return new NotificationFeedDto(
            unread,
            items.Select(n => new NotificationDto(n.Id.Value, n.Type, n.Title, n.Body, n.DataJson, n.ReadAt, n.CreatedAt)).ToList());
    }
}
