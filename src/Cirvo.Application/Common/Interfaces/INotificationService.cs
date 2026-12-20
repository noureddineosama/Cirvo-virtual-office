using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>
/// Cross-cutting notification dispatcher (in-app, SMS, email) honoring user preferences,
/// localized Arabic/English templates, and delivery logging.
/// </summary>
public interface INotificationService
{
    Task DispatchAsync(
        UserId recipientUserId,
        NotificationType type,
        string templateKey,
        IReadOnlyDictionary<string, string>? templateArgs = null,
        string? dataJson = null,
        CancellationToken cancellationToken = default);

    Task DispatchManyAsync(
        IEnumerable<UserId> recipientUserIds,
        NotificationType type,
        string templateKey,
        IReadOnlyDictionary<string, string>? templateArgs = null,
        string? dataJson = null,
        CancellationToken cancellationToken = default);
}
