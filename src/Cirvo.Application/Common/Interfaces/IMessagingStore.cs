using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Messaging.Entities;
using Cirvo.Domain.Tenancy.Entities;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>Persistence abstraction for Chat channels, memberships, and messages.</summary>
public interface IMessagingStore
{
    Task<OrganizationMember?> GetMemberByUserIdAsync(UserId userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Channel>> ListVisibleChannelsAsync(MemberId memberId, CancellationToken cancellationToken = default);

    Task<Channel?> FindChannelByIdAsync(ChannelId id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Message>> ListMessagesAsync(ChannelId channelId, DateTimeOffset? beforeUtc, int limit, CancellationToken cancellationToken = default);

    Task<Message?> FindMessageByIdAsync(ChannelId channelId, MessageId messageId, CancellationToken cancellationToken = default);

    Task<int> CountUnreadMessagesAsync(ChannelId channelId, DateTimeOffset? lastReadAt, CancellationToken cancellationToken = default);

    void AddChannel(Channel channel);

    void AddChannelMember(ChannelMember member);

    void AddMessage(Message message);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

/// <summary>Publishes real-time chat events over Redis Pub/Sub so World Server shards push them to connected clients.</summary>
public interface IChatRealtimePublisher
{
    Task PublishMessageAsync(ChatRealtimeEvent evt, CancellationToken cancellationToken = default);
}

public sealed record ChatRealtimeEvent(
    Guid TenantId,
    Guid ChannelId,
    Guid MessageId,
    Guid SenderMemberId,
    string Body,
    DateTimeOffset SentAt,
    DateTimeOffset? EditedAt,
    bool IsDeleted);
