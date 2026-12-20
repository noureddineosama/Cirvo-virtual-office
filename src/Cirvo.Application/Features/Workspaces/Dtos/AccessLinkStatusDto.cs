namespace Cirvo.Application.Features.Workspaces;

public sealed record AccessLinkStatusDto(
    string Type,
    Guid? WorkspaceId,
    Guid? RoomId,
    bool HostApprovalRequired,
    DateTimeOffset ExpiresAt);
