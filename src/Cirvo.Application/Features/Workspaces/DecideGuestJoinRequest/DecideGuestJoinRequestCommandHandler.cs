using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

internal sealed class DecideGuestJoinRequestCommandHandler(
    IWorkspaceStore store,
    ICurrentUser currentUser,
    IAuditTrail auditTrail,
    TimeProvider clock) : ICommandHandler<DecideGuestJoinRequestCommand>
{
    public async Task<Result> Handle(DecideGuestJoinRequestCommand request, CancellationToken cancellationToken)
    {
        var joinRequest = await store.FindGuestJoinRequestByIdAsync(request.RequestId, cancellationToken);
        if (joinRequest is null)
        {
            return Error.NotFound(ErrorCodes.Workspace.GuestJoinRequestNotFound, "Guest join request not found.");
        }

        var actor = await store.GetMemberByUserIdAsync(currentUser.UserId!.Value, cancellationToken);
        if (actor is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Actor is not a member of this organization.");
        }

        var now = clock.GetUtcNow();
        if (request.Approve)
        {
            joinRequest.Approve(actor.Id, now);
        }
        else
        {
            joinRequest.Deny(actor.Id, now);
        }

        auditTrail.Record(AuditCategory.Access, request.Approve ? "guest_request.approved" : "guest_request.denied", "GuestJoinRequest", joinRequest.Id.Value.ToString());
        await store.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
