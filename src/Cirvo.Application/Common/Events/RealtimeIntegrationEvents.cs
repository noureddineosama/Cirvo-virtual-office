namespace Cirvo.Application.Common.Events;

/// <summary>Published when room visibility or media/recording flags change so World Server shards sync immediately.</summary>
public sealed record RoomRulesChangedEvent(
    Guid TenantId,
    Guid WorkspaceId,
    Guid RoomId,
    string Visibility,
    bool GuestsAllowed,
    bool AllowMicrophone,
    bool AllowCamera,
    bool AllowScreenShare,
    bool RecordingAllowed);

/// <summary>Published when a member's role or status changes (e.g. suspended/removed -> kick from active World Server).</summary>
public sealed record MembershipChangedEvent(
    Guid TenantId,
    Guid UserId,
    string NewStatus,
    string? NewRoleCode);

/// <summary>Published when an access link is revoked so active guest sessions from that link are disconnected.</summary>
public sealed record AccessLinkRevokedEvent(
    Guid TenantId,
    Guid WorkspaceId,
    Guid AccessLinkId);
