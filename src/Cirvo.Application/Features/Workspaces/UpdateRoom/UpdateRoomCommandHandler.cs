using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Workspaces.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

internal sealed class UpdateRoomCommandHandler(IWorkspaceStore store, IAuditTrail auditTrail)
    : ICommandHandler<UpdateRoomCommand>
{
    public async Task<Result> Handle(UpdateRoomCommand request, CancellationToken cancellationToken)
    {
        var room = await store.FindRoomByIdAsync(request.WorkspaceId, request.RoomId, cancellationToken);
        if (room is null)
        {
            return Error.NotFound(ErrorCodes.Workspace.RoomNotFound, "Room not found.");
        }

        room.Update(request.Name.Trim(), request.Type, request.Capacity, request.BoundaryJson, request.SortOrder);
        if (room.AccessRule is not null)
        {
            room.AccessRule.Configure(request.Visibility, request.GuestsAllowed, request.AllowMicrophone, request.AllowCamera, request.AllowScreenShare, request.RecordingAllowed);
        }
        else
        {
            var rule = RoomAccessRule.For(room.Id, request.Visibility);
            rule.Configure(request.Visibility, request.GuestsAllowed, request.AllowMicrophone, request.AllowCamera, request.AllowScreenShare, request.RecordingAllowed);
            store.AddRoomAccessRule(rule);
        }

        auditTrail.Record(AuditCategory.Access, "room.updated", "Room", room.Id.Value.ToString());
        await store.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
