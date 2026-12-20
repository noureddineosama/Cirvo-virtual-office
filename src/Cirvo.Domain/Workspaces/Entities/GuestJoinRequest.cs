using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Workspaces.Entities;

public sealed class GuestJoinRequest : TenantEntity<GuestJoinRequestId>
{
    private GuestJoinRequest()
    {
    }

    public AccessLink? Link { get; private set; }

    public AccessLinkId LinkId { get; private set; }

    public GuestIdentityId GuestIdentityId { get; private set; }

    public RoomId? RoomId { get; private set; }

    public GuestJoinStatus Status { get; private set; }

    public DateTimeOffset RequestedAt { get; private set; }

    public DateTimeOffset? DecidedAt { get; private set; }

    public MemberId? DecidedByMemberId { get; private set; }

    public static GuestJoinRequest Request(AccessLinkId linkId, GuestIdentityId guestId, RoomId? roomId, DateTimeOffset now) => new()
    {
        Id = GuestJoinRequestId.New(),
        LinkId = linkId,
        GuestIdentityId = guestId,
        RoomId = roomId,
        Status = GuestJoinStatus.Requested,
        RequestedAt = now,
    };

    public void Approve(MemberId decidedBy, DateTimeOffset now)
    {
        Status = GuestJoinStatus.Approved;
        DecidedByMemberId = decidedBy;
        DecidedAt = now;
    }

    public void Deny(MemberId decidedBy, DateTimeOffset now)
    {
        Status = GuestJoinStatus.Denied;
        DecidedByMemberId = decidedBy;
        DecidedAt = now;
    }
}
