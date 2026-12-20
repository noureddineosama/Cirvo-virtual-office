namespace Cirvo.Application.Features.Workspaces;

public sealed record GuestJoinRequestDto(
    Guid Id,
    Guid LinkId,
    Guid GuestIdentityId,
    Guid? RoomId,
    string Status,
    DateTimeOffset RequestedAt);
