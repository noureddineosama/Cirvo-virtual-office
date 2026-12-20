using Cirvo.Domain.Enums;

namespace Cirvo.Api.Contracts.Workspaces;

public sealed record CreateWorkspaceRequest(string Name, string Slug);

public sealed record UpdateWorkspaceRequest(string Name);

public sealed record CreateRoomRequest(
    string Name,
    RoomType Type = RoomType.Meeting,
    int? Capacity = null,
    RoomVisibility Visibility = RoomVisibility.MembersOnly,
    bool GuestsAllowed = false,
    bool AllowMicrophone = true,
    bool AllowCamera = true,
    bool AllowScreenShare = true,
    bool RecordingAllowed = false);

public sealed record UpdateRoomRequest(
    string Name,
    RoomType Type = RoomType.Meeting,
    int? Capacity = null,
    string? BoundaryJson = null,
    int? SortOrder = null,
    RoomVisibility Visibility = RoomVisibility.MembersOnly,
    bool GuestsAllowed = false,
    bool AllowMicrophone = true,
    bool AllowCamera = true,
    bool AllowScreenShare = true,
    bool RecordingAllowed = false);

public sealed record CreateMapVersionRequest(int GridWidth, int GridHeight, string DataJson);

public sealed record RecordGuestMinutesRequest(long Minutes);

public sealed record CreateAccessLinkRequest(
    AccessLinkType Type,
    Guid? WorkspaceId = null,
    Guid? RoomId = null,
    int ExpiresInMinutes = 60,
    int? MaxUses = null,
    bool HostApprovalRequired = false,
    bool AllowMicrophone = true,
    bool AllowCamera = true,
    bool AllowScreenShare = false,
    bool AllowChat = true,
    Guid? BoundUserId = null,
    string? BoundPhoneE164 = null);

public sealed record RedeemAccessLinkRequest(string Token, string? GuestDisplayName = null);
