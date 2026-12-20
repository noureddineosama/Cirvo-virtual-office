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

internal sealed class ResendInvitationCommandHandler(
    ITenancyStore tenancyStore,
    IJwtTokenService tokenService,
    ISmsSender smsSender,
    IDevOtpStore devOtpStore,
    IAuditTrail auditTrail,
    TimeProvider clock,
    ILogger<ResendInvitationCommandHandler> logger) : ICommandHandler<ResendInvitationCommand>
{
    public async Task<Result> Handle(ResendInvitationCommand request, CancellationToken cancellationToken)
    {
        var invitation = await tenancyStore.FindInvitationByIdAsync(request.InvitationId, cancellationToken);
        if (invitation is null || invitation.Status != InvitationStatus.Pending)
        {
            return Error.NotFound(ErrorCodes.Invitation.Invalid, "Invitation not found or not pending.");
        }

        var now = clock.GetUtcNow();
        var newToken = tokenService.GenerateOpaqueToken();
        invitation.Resend(tokenService.HashSecret(newToken), now.AddDays(7), now);
        auditTrail.Record(AuditCategory.Membership, "invitation.resent", "Invitation", invitation.Id.Value.ToString());
        await tenancyStore.SaveChangesAsync(cancellationToken);

        var msg = $"Your Cirvo invitation token has been refreshed: {newToken}";
        devOtpStore.Record(invitation.PhoneE164, newToken, msg);
        try
        {
            await smsSender.SendAsync(invitation.PhoneE164, msg, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Invitation resend SMS failed");
        }

        return Result.Success();
    }
}
