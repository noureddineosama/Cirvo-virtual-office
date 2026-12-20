using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Realtime;

/// <summary>Issues a single-use, 60-second WebSocket handshake ticket so the JWT is never placed in a query string.</summary>
internal sealed class CreateRealtimeTicketCommandHandler(
    IWorkspaceStore workspaceStore,
    ITenancyStore tenancyStore,
    IRealtimeTicketStore ticketStore,
    ITenantContext tenantContext,
    ICurrentUser currentUser,
    TimeProvider clock) : ICommandHandler<CreateRealtimeTicketCommand, RealtimeTicketDto>
{
    private static readonly TimeSpan TicketTtl = TimeSpan.FromSeconds(60);

    public async Task<Result<RealtimeTicketDto>> Handle(CreateRealtimeTicketCommand request, CancellationToken cancellationToken)
    {
        if (tenantContext.TenantId is not { } tenantId || currentUser.UserId is not { } userId)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Authenticated tenant user is required.");
        }

        var workspace = await workspaceStore.FindWorkspaceByIdAsync(request.WorkspaceId, cancellationToken);
        if (workspace is null)
        {
            return Error.NotFound(ErrorCodes.Workspace.NotFound, "Workspace not found.");
        }

        var isGuest = currentUser.HasPermission(Permissions.GuestEnter) && !currentUser.HasPermission(Permissions.WorkspacesView);
        var isPrivileged = currentUser.HasPermission(Permissions.WorkspacesManage) || currentUser.HasPermission(Permissions.GuestsApprove);
        var roleCode = isGuest
            ? "Guest"
            : currentUser.HasPermission(Permissions.OrganizationManage)
                ? "OrganizationAdmin"
                : currentUser.HasPermission(Permissions.GuestsApprove)
                    ? "SeniorMentor"
                    : "Student";

        var user = await tenancyStore.FindUserByIdAsync(userId, cancellationToken);
        var displayName = user?.FullName ?? userId.Value.ToString("N")[..8];

        var rooms = await workspaceStore.ListRoomsAsync(workspace.Id, cancellationToken);
        var allowedRestricted = new List<Guid>();
        foreach (var room in rooms)
        {
            var rule = room.AccessRule;
            if (rule is null)
            {
                continue;
            }

            if (rule.Visibility == RoomVisibility.Public
                || (!isGuest && rule.Visibility == RoomVisibility.MembersOnly)
                || isPrivileged)
            {
                allowedRestricted.Add(room.Id.Value);
            }
        }

        var now = clock.GetUtcNow();
        var expiresAt = now.Add(TicketTtl);

        var payload = new RealtimeTicketPayload(
            tenantId.Value,
            workspace.Id.Value,
            userId.Value,
            displayName,
            roleCode,
            isGuest,
            currentUser.Permissions.ToList(),
            allowedRestricted,
            AllowMicrophone: !isGuest,
            AllowCamera: !isGuest,
            AllowScreenShare: !isGuest,
            ExpiresAt: expiresAt);

        var ticket = await ticketStore.IssueAsync(payload, TicketTtl, cancellationToken);
        return new RealtimeTicketDto(ticket, "/hubs/world", workspace.Id.Value, expiresAt);
    }
}
