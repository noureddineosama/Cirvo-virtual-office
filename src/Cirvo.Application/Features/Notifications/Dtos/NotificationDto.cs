using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Notifications.Entities;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Notifications;

public sealed record NotificationDto(
    Guid Id,
    NotificationType Type,
    string Title,
    string? Body,
    string? DataJson,
    DateTimeOffset? ReadAt,
    DateTimeOffset CreatedAt);
