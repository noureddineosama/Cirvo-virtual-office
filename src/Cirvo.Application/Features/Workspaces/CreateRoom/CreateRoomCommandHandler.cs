using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Workspaces.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

internal sealed class CreateRoomCommandHandler(IWorkspaceStore store, IAuditTrail auditTrail)
    : ICommandHandler<CreateRoomCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
    {
        var org = await store.GetCurrentOrganizationAsync(cancellationToken);
        if (org is null || !org.CanCreateContent)
        {
            return Error.Forbidden(ErrorCodes.Organization.CannotCreateContent, "Organization cannot create content.");
        }

        var workspace = await store.FindWorkspaceByIdAsync(request.WorkspaceId, cancellationToken);
        if (workspace is null)
        {
            return Error.NotFound(ErrorCodes.Workspace.NotFound, "Workspace not found.");
        }

        var room = Room.Create(workspace.Id, request.Name.Trim(), request.Type, request.Capacity);
        var rule = RoomAccessRule.For(room.Id, request.Visibility);
        rule.Configure(request.Visibility, request.GuestsAllowed, request.AllowMicrophone, request.AllowCamera, request.AllowScreenShare, request.RecordingAllowed);

        store.AddRoom(room);
        store.AddRoomAccessRule(rule);
        auditTrail.Record(AuditCategory.Access, "room.created", "Room", room.Id.Value.ToString());
        await store.SaveChangesAsync(cancellationToken);
        return room.Id.Value;
    }
}
