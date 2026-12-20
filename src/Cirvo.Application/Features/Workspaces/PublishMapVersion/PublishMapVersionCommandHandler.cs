using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Workspaces.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

internal sealed class PublishMapVersionCommandHandler(
    IWorkspaceStore store,
    ICurrentUser currentUser,
    IAuditTrail auditTrail,
    TimeProvider clock) : ICommandHandler<PublishMapVersionCommand>
{
    public async Task<Result> Handle(PublishMapVersionCommand request, CancellationToken cancellationToken)
    {
        var workspace = await store.FindWorkspaceByIdAsync(request.WorkspaceId, cancellationToken);
        if (workspace is null)
        {
            return Error.NotFound(ErrorCodes.Workspace.NotFound, "Workspace not found.");
        }

        var map = await store.FindMapVersionByIdAsync(request.WorkspaceId, request.MapVersionId, cancellationToken);
        if (map is null)
        {
            return Error.NotFound(ErrorCodes.Workspace.MapVersionNotFound, "Map version not found.");
        }

        var actor = await store.GetMemberByUserIdAsync(currentUser.UserId!.Value, cancellationToken);
        if (actor is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Actor is not a member of this organization.");
        }

        map.Publish(actor.Id, clock.GetUtcNow());
        workspace.SetCurrentMapVersion(map.Id);
        auditTrail.Record(AuditCategory.Access, "map.published", "MapVersion", map.Id.Value.ToString());
        await store.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
