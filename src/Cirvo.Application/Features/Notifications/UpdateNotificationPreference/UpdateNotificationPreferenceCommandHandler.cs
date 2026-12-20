using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Notifications.Entities;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Notifications;

internal sealed class UpdateNotificationPreferenceCommandHandler(INotificationStore store, ICurrentUser currentUser)
    : ICommandHandler<UpdateNotificationPreferenceCommand>
{
    public async Task<Result> Handle(UpdateNotificationPreferenceCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized(ErrorCodes.Auth.Unauthenticated, "Sign in required.");
        }

        var pref = await store.FindPreferenceAsync(userId, request.Type, cancellationToken);
        if (pref is null)
        {
            pref = NotificationPreference.For(userId, request.Type);
            store.AddPreference(pref);
        }

        pref.Update(request.InApp, request.Sms, request.Email);
        await store.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
