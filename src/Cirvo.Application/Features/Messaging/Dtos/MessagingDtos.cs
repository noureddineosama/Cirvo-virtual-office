namespace Cirvo.Application.Features.Messaging;

public sealed record ChannelDto(
    Guid Id,
    string Kind,
    string? Name,
    Guid? TeamId,
    bool IsArchived,
    int MemberCount,
    int UnreadCount);

public sealed record MessageDto(
    Guid Id,
    Guid ChannelId,
    Guid SenderMemberId,
    string Body,
    DateTimeOffset SentAt,
    DateTimeOffset? EditedAt,
    bool IsDeleted);
