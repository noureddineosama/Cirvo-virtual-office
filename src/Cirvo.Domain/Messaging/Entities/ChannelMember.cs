using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Messaging.Entities;

public sealed class ChannelMember : TenantEntity<ChannelMemberId>
{
    private ChannelMember()
    {
    }

    public Channel? Channel { get; private set; }

    public ChannelId ChannelId { get; private set; }

    public MemberId MemberId { get; private set; }

    public DateTimeOffset? LastReadAt { get; private set; }

    public static ChannelMember Join(ChannelId channelId, MemberId memberId) => new() { Id = ChannelMemberId.New(), ChannelId = channelId, MemberId = memberId };

    public void MarkRead(DateTimeOffset now) => LastReadAt = now;
}
