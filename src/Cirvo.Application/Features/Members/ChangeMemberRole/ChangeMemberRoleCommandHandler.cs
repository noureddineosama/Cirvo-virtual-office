using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Members;

internal sealed class ChangeMemberRoleCommandHandler(ITenancyStore tenancyStore, IAuditTrail auditTrail)
    : ICommandHandler<ChangeMemberRoleCommand>
{
    public async Task<Result> Handle(ChangeMemberRoleCommand request, CancellationToken cancellationToken)
    {
        var member = await tenancyStore.FindMemberByIdAsync(request.MemberId, cancellationToken);
        if (member is null)
        {
            return Error.NotFound(ErrorCodes.Auth.MemberNotFound, "Member not found.");
        }

        var role = await tenancyStore.FindRoleByCodeAsync(request.RoleCode.Trim(), cancellationToken);
        if (role is null || role.IsPlatformScope)
        {
            return Error.Validation(ErrorCodes.Validation.Failed, "Invalid role.");
        }

        member.ChangeRole(role.Id);
        auditTrail.Record(AuditCategory.Membership, "member.role_changed", "OrganizationMember", member.Id.Value.ToString(), reason: role.Code);
        await tenancyStore.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
