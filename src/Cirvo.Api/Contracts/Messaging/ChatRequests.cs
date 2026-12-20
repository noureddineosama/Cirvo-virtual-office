using Cirvo.Domain.Enums;

namespace Cirvo.Api.Contracts.Messaging;

public sealed record CreateChannelRequest(
    ChannelKind Kind,
    string? Name = null,
    Guid? TeamId = null,
    IReadOnlyList<Guid>? InitialMemberIds = null);

public sealed record AddChannelMemberRequest(Guid MemberId);

public sealed record SendMessageRequest(string Body);

public sealed record EditMessageRequest(string Body);
