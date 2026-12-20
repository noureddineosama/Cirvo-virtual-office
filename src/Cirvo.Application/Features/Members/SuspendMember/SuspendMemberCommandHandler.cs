using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Members;

internal sealed class SuspendMemberCommandHandler(
    ITenancyStore tenancyStore,
    IAuthStore authStore,
    ISessionValidator sessionValidator,
    IAuditTrail auditTrail,
    ICurrentUser currentUser,
    ITenantContext tenantContext,
    TimeProvider clock) : ICommandHandler<SuspendMemberCommand>
{
    public async Task<Result> Handle(SuspendMemberCommand request, CancellationToken cancellationToken)
    {
        var member = await tenancyStore.FindMemberByIdAsync(request.MemberId, cancellationToken);
        if (member is null)
        {
            return Error.NotFound(ErrorCodes.Auth.MemberNotFound, "Member not found.");
        }

        var now = clock.GetUtcNow();
        member.Suspend(now);
        var revoked = await authStore.RevokeAllSessionsForUserAsync(
            member.UserId,
            now,
            request.Reason ?? "Member suspended",
            currentUser.UserId,
            new OrganizationId(tenantContext.RequireTenantId().Value),
            cancellationToken);

        auditTrail.Record(AuditCategory.Membership, "member.suspended", "OrganizationMember", member.Id.Value.ToString(), reason: request.Reason);
        await tenancyStore.SaveChangesAsync(cancellationToken);
        await sessionValidator.InvalidateSessionsAsync(revoked, cancellationToken);
        return Result.Success();
    }
}
