using System.Text.Json;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Realtime;

internal sealed class ModerateParticipantCommandHandler(
    IWorkspaceStore workspaceStore,
    IMediaProvider mediaProvider,
    ITenantContext tenantContext,
    IAuditTrail auditTrail) : ICommandHandler<ModerateParticipantCommand>
{
    public async Task<Result> Handle(ModerateParticipantCommand request, CancellationToken cancellationToken)
    {
        if (tenantContext.TenantId is not { } tenantId)
        {
            return Error.Forbidden(ErrorCodes.Tenant.NotResolved, "Tenant is not resolved.");
        }

        var room = await workspaceStore.FindRoomAsync(request.RoomId, cancellationToken);
        if (room is null)
        {
            return Error.NotFound(ErrorCodes.Workspace.RoomNotFound, "Room not found.");
        }

        var roomName = $"t-{tenantId.Value:N}-r-{room.Id.Value:N}";
        await mediaProvider.ModerateAsync(
            roomName,
            request.TargetParticipantId.ToString("N"),
            request.Action,
            request.Reason,
            cancellationToken);

        auditTrail.Record(
            AuditCategory.Access,
            $"media.moderation.{request.Action.ToString().ToLowerInvariant()}",
            "Room",
            room.Id.Value.ToString(),
            reason: request.Reason,
            afterJson: JsonSerializer.Serialize(new { request.TargetParticipantId, Action = request.Action.ToString() }));

        await workspaceStore.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
