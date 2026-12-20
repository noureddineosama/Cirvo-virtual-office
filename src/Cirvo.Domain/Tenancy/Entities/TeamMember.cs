using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Tenancy.Entities;

public sealed class TeamMember : TenantEntity<TeamMemberId>
{
    private TeamMember()
    {
    }

    public Team? Team { get; private set; }

    public TeamId TeamId { get; private set; }

    public MemberId MemberId { get; private set; }

    public DateTimeOffset JoinedAt { get; private set; }

    public DateTimeOffset? LeftAt { get; private set; }

    public static TeamMember Join(TeamId teamId, MemberId memberId, DateTimeOffset now) => new()
    {
        Id = TeamMemberId.New(),
        TeamId = teamId,
        MemberId = memberId,
        JoinedAt = now,
    };

    public void Leave(DateTimeOffset now) => LeftAt ??= now;
}
