namespace Cirvo.Application.Features.Workspaces;

public sealed record AccessLinkDto(
    Guid Id,
    string Type,
    Guid? WorkspaceId,
    Guid? RoomId,
    string Status,
    DateTimeOffset ExpiresAt,
    int? MaxUses,
    int UseCount,
    bool HostApprovalRequired,
    bool AllowMicrophone,
    bool AllowCamera,
    bool AllowScreenShare,
    bool AllowChat,
    DateTimeOffset CreatedAt);
