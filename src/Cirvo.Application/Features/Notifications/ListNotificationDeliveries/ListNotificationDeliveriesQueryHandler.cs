using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Notifications.Entities;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Notifications;

internal sealed class ListNotificationDeliveriesQueryHandler(INotificationStore store, ICurrentUser currentUser)
    : IQueryHandler<ListNotificationDeliveriesQuery, IReadOnlyList<NotificationDeliveryDto>>
{
    public async Task<Result<IReadOnlyList<NotificationDeliveryDto>>> Handle(ListNotificationDeliveriesQuery request, CancellationToken cancellationToken)
    {
        var userFilter = currentUser.HasPermission(Permissions.OrganizationManage) ? null : currentUser.UserId;
        var list = await store.ListDeliveriesAsync(userFilter, request.Limit, cancellationToken);
        return list.Select(d => new NotificationDeliveryDto(
            d.Id.Value,
            d.NotificationId?.Value,
            d.Channel,
            d.Destination,
            d.TemplateKey,
            d.Status,
            d.Provider,
            d.AttemptCount,
            d.ErrorCode,
            d.SentAt,
            d.CreatedAt)).ToList();
    }
}
