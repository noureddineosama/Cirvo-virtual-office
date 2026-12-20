using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Notifications.Entities;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Notifications;

public sealed record NotificationDeliveryDto(
    Guid Id,
    Guid? NotificationId,
    NotificationChannel Channel,
    string Destination,
    string TemplateKey,
    DeliveryStatus Status,
    string? Provider,
    int AttemptCount,
    string? ErrorCode,
    DateTimeOffset? SentAt,
    DateTimeOffset CreatedAt);
