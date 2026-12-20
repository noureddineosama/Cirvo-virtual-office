using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Messaging.Entities;

/// <summary>Channel or direct conversation (P1, behind the <c>messaging</c> feature flag).</summary>
public sealed class Channel : TenantAggregate<ChannelId>
{
    private Channel()
    {
    }

    private readonly List<ChannelMember> _members = [];

    public IReadOnlyCollection<ChannelMember> Members => _members;

    public ChannelKind Kind { get; private set; }

    public string? Name { get; private set; }

    public TeamId? TeamId { get; private set; }

    public DateTimeOffset? ArchivedAt { get; private set; }

    public static Channel Create(ChannelKind kind, string? name, TeamId? teamId) => new() { Id = ChannelId.New(), Kind = kind, Name = name, TeamId = teamId };
}
