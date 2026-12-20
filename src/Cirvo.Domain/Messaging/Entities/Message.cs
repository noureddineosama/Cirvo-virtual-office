using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Messaging.Entities;

public sealed class Message : TenantRecord<MessageId>
{
    private Message()
    {
    }

    public ChannelId ChannelId { get; private set; }

    public MemberId SenderMemberId { get; private set; }

    public string Body { get; private set; } = string.Empty;

    public DateTimeOffset SentAt { get; private set; }

    public DateTimeOffset? EditedAt { get; private set; }

    public DateTimeOffset? DeletedAt { get; private set; }

    public static Message Send(ChannelId channelId, MemberId sender, string body, DateTimeOffset now) => new()
    {
        Id = MessageId.New(),
        ChannelId = channelId,
        SenderMemberId = sender,
        Body = Guard.AgainstNullOrWhiteSpace(body),
        SentAt = now,
    };

    public bool IsDeleted => DeletedAt.HasValue;

    public void Edit(string newBody, DateTimeOffset now)
    {
        Body = Guard.AgainstNullOrWhiteSpace(newBody, nameof(newBody)).Trim();
        EditedAt = now;
    }

    public void SoftDelete(DateTimeOffset now)
    {
        DeletedAt = now;
        Body = string.Empty;
    }
}
