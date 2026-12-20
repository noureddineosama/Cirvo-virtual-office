using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Tenancy.Entities;

/// <summary>Which mentor looks after which team.</summary>
public sealed class MentorAssignment : TenantEntity<MentorAssignmentId>
{
    private MentorAssignment()
    {
    }

    public Team? Team { get; private set; }

    public TeamId TeamId { get; private set; }

    public MemberId MentorMemberId { get; private set; }

    public DateTimeOffset AssignedAt { get; private set; }

    public DateTimeOffset? UnassignedAt { get; private set; }

    public static MentorAssignment Assign(TeamId teamId, MemberId mentorMemberId, DateTimeOffset now) => new()
    {
        Id = MentorAssignmentId.New(),
        TeamId = teamId,
        MentorMemberId = mentorMemberId,
        AssignedAt = now,
    };

    public void Unassign(DateTimeOffset now) => UnassignedAt ??= now;
}
