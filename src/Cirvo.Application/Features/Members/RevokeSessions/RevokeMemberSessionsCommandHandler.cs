using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Members;

internal sealed class RevokeMemberSessionsCommandHandler(
    IAuthStore authStore,
    ISessionValidator sessionValidator,
    IAuditTrail auditTrail,
    ICurrentUser currentUser,
    ITenantContext tenantContext,
    TimeProvider clock) : ICommandHandler<RevokeMemberSessionsCommand>
{
    public async Task<Result> Handle(RevokeMemberSessionsCommand request, CancellationToken cancellationToken)
    {
        var member = await authStore.FindTenantMemberAsync(request.MemberId, cancellationToken);
        if (member is null)
        {
            return Error.NotFound(ErrorCodes.Auth.MemberNotFound, "Member not found.");
        }

        var now = clock.GetUtcNow();
        var orgId = new OrganizationId(tenantContext.RequireTenantId().Value);
        var revokedIds = await authStore.RevokeAllSessionsForUserAsync(
            member.UserId,
            now,
            request.Reason.Trim(),
            revokedByUserId: currentUser.UserId,
            organizationId: orgId,
            cancellationToken: cancellationToken);

        auditTrail.Record(
            AuditCategory.Security,
            "member.sessions_revoked",
            targetType: "OrganizationMember",
            targetId: member.MemberId.Value.ToString(),
            reason: request.Reason.Trim());

        await authStore.SaveChangesAsync(cancellationToken);
        await sessionValidator.InvalidateSessionsAsync(revokedIds, cancellationToken);
        return Result.Success();
    }
}
