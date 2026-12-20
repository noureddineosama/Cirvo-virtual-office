namespace Cirvo.Application.Features.Workspaces;

public sealed record RedeemAccessLinkResultDto(
    string Type,
    Guid OrganizationId,
    Guid? WorkspaceId,
    Guid? RoomId,
    bool AwaitingApproval,
    Guid? GuestIdentityId,
    Guid? JoinRequestId,
    string? GuestAccessToken,
    DateTimeOffset? ExpiresAt);
