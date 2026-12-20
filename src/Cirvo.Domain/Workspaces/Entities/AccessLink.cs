using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Workspaces.Entities;

/// <summary>Access link. Only the SHA-256 of the 256-bit token is stored; status is derived (Active/Used/Expired/Revoked).</summary>
public sealed class AccessLink : TenantAggregate<AccessLinkId>
{
    private AccessLink()
    {
    }

    private readonly List<AccessLinkUsage> _usages = [];

    public IReadOnlyCollection<AccessLinkUsage> Usages => _usages;

    private readonly List<GuestIdentity> _guests = [];

    public IReadOnlyCollection<GuestIdentity> Guests => _guests;

    private readonly List<GuestJoinRequest> _joinRequests = [];

    public IReadOnlyCollection<GuestJoinRequest> JoinRequests => _joinRequests;

    public AccessLinkType Type { get; private set; }

    public string TokenHash { get; private set; } = string.Empty;

    public WorkspaceId? WorkspaceId { get; private set; }

    public RoomId? RoomId { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public int? MaxUses { get; private set; }

    public int UseCount { get; private set; }

    public bool HostApprovalRequired { get; private set; }

    public bool AllowMicrophone { get; private set; }

    public bool AllowCamera { get; private set; }

    public bool AllowScreenShare { get; private set; }

    public bool AllowChat { get; private set; }

    /// <summary>Passwordless links are bound to one person; member invitations to one phone.</summary>
    public UserId? BoundUserId { get; private set; }

    public string? BoundPhoneE164 { get; private set; }

    public MemberId CreatedByMemberId { get; private set; }

    public DateTimeOffset? UsedAt { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    public MemberId? RevokedByMemberId { get; private set; }

    public static AccessLink Create(AccessLinkType type, string tokenHash, WorkspaceId? workspaceId, RoomId? roomId, DateTimeOffset expiresAt, int? maxUses, MemberId createdBy) => new()
    {
        Id = AccessLinkId.New(),
        Type = type,
        TokenHash = Guard.AgainstNullOrWhiteSpace(tokenHash),
        WorkspaceId = workspaceId,
        RoomId = roomId,
        ExpiresAt = expiresAt,
        MaxUses = maxUses,
        CreatedByMemberId = createdBy,
    };

    public void Configure(
        bool hostApprovalRequired,
        bool allowMicrophone,
        bool allowCamera,
        bool allowScreenShare,
        bool allowChat,
        UserId? boundUserId = null,
        string? boundPhoneE164 = null)
    {
        HostApprovalRequired = hostApprovalRequired;
        AllowMicrophone = allowMicrophone;
        AllowCamera = allowCamera;
        AllowScreenShare = allowScreenShare;
        AllowChat = allowChat;
        BoundUserId = boundUserId;
        BoundPhoneE164 = boundPhoneE164;
    }

    public AccessLinkStatus GetStatus(DateTimeOffset now)
    {
        if (RevokedAt is not null)
        {
            return AccessLinkStatus.Revoked;
        }

        if (ExpiresAt <= now)
        {
            return AccessLinkStatus.Expired;
        }

        if (MaxUses is { } cap && UseCount >= cap)
        {
            return AccessLinkStatus.Used;
        }

        if (Type == AccessLinkType.PasswordlessAccess && UsedAt is not null)
        {
            return AccessLinkStatus.Used;
        }

        return AccessLinkStatus.Active;
    }

    public bool IsUsable(DateTimeOffset now) => GetStatus(now) == AccessLinkStatus.Active;

    public void Revoke(MemberId revokedBy, DateTimeOffset now)
    {
        RevokedAt ??= now;
        RevokedByMemberId ??= revokedBy;
    }
}
