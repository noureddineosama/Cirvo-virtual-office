using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Notifications.Entities;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Notifications;

public sealed record NotificationFeedDto(
    int UnreadCount,
    IReadOnlyList<NotificationDto> Items);
