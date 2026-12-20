using System.Text.Json;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Microsoft.Extensions.Logging;

namespace Cirvo.Application.Features.Members;

internal sealed class AdminChangeMemberPhoneCommandHandler(
    IAuthStore authStore,
    IPhoneNumberParser phoneParser,
    ISessionValidator sessionValidator,
    ISmsSender smsSender,
    IAuditTrail auditTrail,
    ICurrentUser currentUser,
    ITenantContext tenantContext,
    TimeProvider clock,
    ILogger<AdminChangeMemberPhoneCommandHandler> logger) : ICommandHandler<AdminChangeMemberPhoneCommand>
{
    public async Task<Result> Handle(AdminChangeMemberPhoneCommand request, CancellationToken cancellationToken)
    {
        if (!phoneParser.TryParseE164(request.NewPhoneE164, out var newPhone, out _))
        {
            return Error.Validation(ErrorCodes.Validation.Failed, "Phone number must be valid E.164.", new Dictionary<string, string[]>
            {
                ["newPhoneE164"] = ["Phone number must be a valid E.164 number."]
            });
        }

        var member = await authStore.FindTenantMemberAsync(request.MemberId, cancellationToken);
        if (member is null)
        {
            return Error.NotFound(ErrorCodes.Auth.MemberNotFound, "Member not found.");
        }

        if (await authStore.PhoneExistsAsync(newPhone, excludingUserId: member.UserId, cancellationToken))
        {
            return Error.Conflict(ErrorCodes.Auth.PhoneInUse, "Phone number cannot be used.");
        }

        var user = await authStore.FindUserByIdAsync(member.UserId, cancellationToken);
        if (user is null)
        {
            return Error.NotFound(ErrorCodes.Auth.MemberNotFound, "Member not found.");
        }

        var now = clock.GetUtcNow();
        var oldPhone = user.PhoneE164;
        var reason = request.Reason.Trim();
        var orgId = new OrganizationId(tenantContext.RequireTenantId().Value);

        user.ChangePhone(newPhone, now);
        var revokedIds = await authStore.RevokeAllSessionsForUserAsync(
            user.Id,
            now,
            $"Admin phone change: {reason}",
            revokedByUserId: currentUser.UserId,
            organizationId: orgId,
            cancellationToken: cancellationToken);

        auditTrail.Record(
            AuditCategory.Security,
            "member.phone_changed",
            targetType: "OrganizationMember",
            targetId: member.MemberId.Value.ToString(),
            reason: reason,
            beforeJson: JsonSerializer.Serialize(new { phoneE164 = oldPhone }),
            afterJson: JsonSerializer.Serialize(new { phoneE164 = newPhone }));

        await authStore.SaveChangesAsync(cancellationToken);
        await sessionValidator.InvalidateSessionsAsync(revokedIds, cancellationToken);

        try
        {
            await smsSender.SendAsync(
                oldPhone,
                "Your Cirvo account phone number was updated by your organization administrator and active sessions were signed out. Contact your admin if you did not expect this.",
                cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Failed to notify old phone number after admin phone change for member {MemberId}", member.MemberId);
        }

        return Result.Success();
    }
}
