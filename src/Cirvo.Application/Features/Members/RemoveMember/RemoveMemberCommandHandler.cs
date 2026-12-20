using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Members;

internal sealed class RemoveMemberCommandHandler(
    ITenancyStore tenancyStore,
    IAuthStore authStore,
    ISessionValidator sessionValidator,
    IAuditTrail auditTrail,
    ICurrentUser currentUser,
    ITenantContext tenantContext,
    TimeProvider clock) : ICommandHandler<RemoveMemberCommand>
{
    public async Task<Result> Handle(RemoveMemberCommand request, CancellationToken cancellationToken)
    {
        var member = await tenancyStore.FindMemberByIdAsync(request.MemberId, cancellationToken);
        if (member is null)
        {
            return Error.NotFound(ErrorCodes.Auth.MemberNotFound, "Member not found.");
        }

        var now = clock.GetUtcNow();
        member.Remove(now);
        var revoked = await authStore.RevokeAllSessionsForUserAsync(
            member.UserId,
            now,
            "Member removed",
            currentUser.UserId,
            new OrganizationId(tenantContext.RequireTenantId().Value),
            cancellationToken);

        auditTrail.Record(AuditCategory.Membership, "member.removed", "OrganizationMember", member.Id.Value.ToString());
        await tenancyStore.SaveChangesAsync(cancellationToken);
        await sessionValidator.InvalidateSessionsAsync(revoked, cancellationToken);
        return Result.Success();
    }
}
