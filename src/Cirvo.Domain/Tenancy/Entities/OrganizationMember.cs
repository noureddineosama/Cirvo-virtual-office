using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Tenancy.Entities;

/// <summary>A user's membership of the organization (one active organization per user — ADR-007).</summary>
public sealed class OrganizationMember : TenantAggregate<MemberId>
{
    private OrganizationMember()
    {
    }

    public UserId UserId { get; private set; }

    public RoleId RoleId { get; private set; }

    public MembershipStatus Status { get; private set; }

    public MemberId? InvitedByMemberId { get; private set; }

    public DateTimeOffset? JoinedAt { get; private set; }

    public DateTimeOffset? SuspendedAt { get; private set; }

    public DateTimeOffset? RemovedAt { get; private set; }

    public DateTimeOffset? LastSeenAt { get; private set; }

    public static OrganizationMember Add(UserId userId, RoleId roleId, MembershipStatus status, MemberId? invitedBy) => new()
    {
        Id = MemberId.New(),
        UserId = userId,
        RoleId = roleId,
        Status = status,
        InvitedByMemberId = invitedBy,
    };

    public void Activate(DateTimeOffset now)
    {
        Status = MembershipStatus.Active;
        JoinedAt ??= now;
        SuspendedAt = null;
    }

    public void ChangeRole(RoleId roleId) => RoleId = roleId;

    public void Suspend(DateTimeOffset now)
    {
        Status = MembershipStatus.Suspended;
        SuspendedAt = now;
    }

    public void Reactivate()
    {
        Status = MembershipStatus.Active;
        SuspendedAt = null;
    }

    public void Remove(DateTimeOffset now)
    {
        Status = MembershipStatus.Removed;
        RemovedAt = now;
    }
}
