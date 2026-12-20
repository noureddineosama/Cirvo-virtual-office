using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Workspaces.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

internal sealed class ArchiveWorkspaceCommandHandler(IWorkspaceStore store, IAuditTrail auditTrail, TimeProvider clock)
    : ICommandHandler<ArchiveWorkspaceCommand>
{
    public async Task<Result> Handle(ArchiveWorkspaceCommand request, CancellationToken cancellationToken)
    {
        var workspace = await store.FindWorkspaceByIdAsync(request.WorkspaceId, cancellationToken);
        if (workspace is null)
        {
            return Error.NotFound(ErrorCodes.Workspace.NotFound, "Workspace not found.");
        }

        workspace.Archive(clock.GetUtcNow());
        auditTrail.Record(AuditCategory.Access, "workspace.archived", "Workspace", workspace.Id.Value.ToString());
        await store.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
