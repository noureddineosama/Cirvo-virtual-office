using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Members;

internal sealed class ReactivateMemberCommandHandler(ITenancyStore tenancyStore, IAuditTrail auditTrail)
    : ICommandHandler<ReactivateMemberCommand>
{
    public async Task<Result> Handle(ReactivateMemberCommand request, CancellationToken cancellationToken)
    {
        var member = await tenancyStore.FindMemberByIdAsync(request.MemberId, cancellationToken);
        if (member is null)
        {
            return Error.NotFound(ErrorCodes.Auth.MemberNotFound, "Member not found.");
        }

        member.Reactivate();
        auditTrail.Record(AuditCategory.Membership, "member.reactivated", "OrganizationMember", member.Id.Value.ToString());
        await tenancyStore.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
