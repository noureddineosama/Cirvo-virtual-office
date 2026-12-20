using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Workspaces.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

internal sealed class ArchiveRoomCommandHandler(IWorkspaceStore store, IAuditTrail auditTrail, TimeProvider clock)
    : ICommandHandler<ArchiveRoomCommand>
{
    public async Task<Result> Handle(ArchiveRoomCommand request, CancellationToken cancellationToken)
    {
        var room = await store.FindRoomByIdAsync(request.WorkspaceId, request.RoomId, cancellationToken);
        if (room is null)
        {
            return Error.NotFound(ErrorCodes.Workspace.RoomNotFound, "Room not found.");
        }

        room.Archive(clock.GetUtcNow());
        auditTrail.Record(AuditCategory.Access, "room.archived", "Room", room.Id.Value.ToString());
        await store.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
