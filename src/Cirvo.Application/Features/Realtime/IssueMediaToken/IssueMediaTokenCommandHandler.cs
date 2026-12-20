using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Realtime;

/// <summary>Issues a short-lived LiveKit token scoped by: room policy ∩ role ∩ link flags.</summary>
internal sealed class IssueMediaTokenCommandHandler(
    IWorkspaceStore workspaceStore,
    ITenancyStore tenancyStore,
    IMediaProvider mediaProvider,
    ITenantContext tenantContext,
    ICurrentUser currentUser) : ICommandHandler<IssueMediaTokenCommand, MediaTokenDto>
{
    private static readonly TimeSpan TokenTtl = TimeSpan.FromMinutes(15);

    public async Task<Result<MediaTokenDto>> Handle(IssueMediaTokenCommand request, CancellationToken cancellationToken)
    {
        if (tenantContext.TenantId is not { } tenantId || currentUser.UserId is not { } userId)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Authenticated user required.");
        }

        var room = await workspaceStore.FindRoomAsync(request.RoomId, cancellationToken);
        var rule = room?.AccessRule;
        if (room is null || rule is null)
        {
            return Error.NotFound(ErrorCodes.Workspace.RoomNotFound, "Room not found.");
        }

        var isGuest = currentUser.HasPermission(Permissions.GuestEnter) && !currentUser.HasPermission(Permissions.WorkspacesView);
        if (isGuest && (!rule.GuestsAllowed || rule.Visibility != RoomVisibility.Public))
        {
            return Error.Forbidden(ErrorCodes.Realtime.RoomAccessDenied, "Guests are not allowed in this room.");
        }

        var isHost = currentUser.HasPermission(Permissions.MediaModerate);
        var canMic = (isHost || rule.AllowMicrophone) && (request.LinkAllowMicrophone ?? true);
        var canCam = (isHost || rule.AllowCamera) && (request.LinkAllowCamera ?? true);
        var canScreen = (isHost || rule.AllowScreenShare) && (request.LinkAllowScreenShare ?? true);

        var user = await tenancyStore.FindUserByIdAsync(userId, cancellationToken);
        var roomName = $"t-{tenantId.Value:N}-r-{room.Id.Value:N}";
        var result = await mediaProvider.IssueScopedTokenAsync(
            new MediaTokenRequest(
                roomName,
                userId.Value.ToString("N"),
                user?.FullName ?? userId.Value.ToString("N")[..8],
                CanPublishAudio: canMic,
                CanPublishVideo: canCam,
                CanPublishScreen: canScreen,
                CanSubscribe: true,
                CanPublishData: true,
                Ttl: TokenTtl),
            cancellationToken);

        return new MediaTokenDto(
            result.Token,
            result.ServerUrl,
            result.RoomName,
            canMic,
            canCam,
            canScreen,
            CanSubscribe: true,
            result.ExpiresAt);
    }
}
