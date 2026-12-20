using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Notifications.Entities;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Notifications;

internal sealed class GetNotificationPreferencesQueryHandler(INotificationStore store, ICurrentUser currentUser)
    : IQueryHandler<GetNotificationPreferencesQuery, IReadOnlyList<NotificationPreferenceDto>>
{
    public async Task<Result<IReadOnlyList<NotificationPreferenceDto>>> Handle(GetNotificationPreferencesQuery request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized(ErrorCodes.Auth.Unauthenticated, "Sign in required.");
        }

        var saved = (await store.ListPreferencesAsync(userId, cancellationToken)).ToDictionary(p => p.Type);
        var result = Enum.GetValues<NotificationType>()
            .Select(type => saved.TryGetValue(type, out var p)
                ? new NotificationPreferenceDto(type, p.InApp, p.Sms, p.Email)
                : new NotificationPreferenceDto(
                    type,
                    InApp: true,
                    Sms: type is NotificationType.InvitationReceived or NotificationType.OtpCode,
                    Email: type is NotificationType.DailySummary or NotificationType.TrialEnding or NotificationType.UploadFailed))
            .ToList();

        return result;
    }
}
