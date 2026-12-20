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

internal sealed class RevokeAccessLinkCommandHandler(
    IWorkspaceStore store,
    IAuditTrail auditTrail,
    ICurrentUser currentUser,
    TimeProvider clock) : ICommandHandler<RevokeAccessLinkCommand>
{
    public async Task<Result> Handle(RevokeAccessLinkCommand request, CancellationToken cancellationToken)
    {
        var link = await store.FindAccessLinkByIdAsync(request.LinkId, cancellationToken);
        if (link is null)
        {
            return Error.NotFound(ErrorCodes.Link.Invalid, "Link not found.");
        }

        var actor = await store.GetMemberByUserIdAsync(currentUser.UserId!.Value, cancellationToken);
        if (actor is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Actor is not a member of this organization.");
        }

        if (!currentUser.HasPermission(Permissions.WorkspacesManage) && link.CreatedByMemberId != actor.Id)
        {
            return Error.NotFound(ErrorCodes.Link.Invalid, "Link not found.");
        }

        link.Revoke(actor.Id, clock.GetUtcNow());
        auditTrail.Record(AuditCategory.Access, "access_link.revoked", "AccessLink", link.Id.Value.ToString());
        await store.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
