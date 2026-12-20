using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Notifications.Entities;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Notifications;

internal sealed class MarkAllNotificationsReadCommandHandler(INotificationStore store, ICurrentUser currentUser, TimeProvider clock)
    : ICommandHandler<MarkAllNotificationsReadCommand>
{
    public async Task<Result> Handle(MarkAllNotificationsReadCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized(ErrorCodes.Auth.Unauthenticated, "Sign in required.");
        }

        await store.MarkAllReadAsync(userId, clock.GetUtcNow(), cancellationToken);
        await store.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
