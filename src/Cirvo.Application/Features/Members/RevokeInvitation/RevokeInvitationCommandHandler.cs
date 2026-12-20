using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Identity;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Domain.Results;
using Cirvo.Domain.Tenancy.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Cirvo.Application.Features.Members;

internal sealed class RevokeInvitationCommandHandler(
    ITenancyStore tenancyStore,
    IAuditTrail auditTrail,
    TimeProvider clock) : ICommandHandler<RevokeInvitationCommand>
{
    public async Task<Result> Handle(RevokeInvitationCommand request, CancellationToken cancellationToken)
    {
        var invitation = await tenancyStore.FindInvitationByIdAsync(request.InvitationId, cancellationToken);
        if (invitation is null)
        {
            return Error.NotFound(ErrorCodes.Invitation.Invalid, "Invitation not found.");
        }

        invitation.Revoke(clock.GetUtcNow());
        auditTrail.Record(AuditCategory.Membership, "invitation.revoked", "Invitation", invitation.Id.Value.ToString());
        await tenancyStore.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
