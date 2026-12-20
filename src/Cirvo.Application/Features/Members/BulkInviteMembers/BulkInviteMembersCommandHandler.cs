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

internal sealed class BulkInviteMembersCommandHandler(
    ITenancyStore tenancyStore,
    IEntitlementService entitlements,
    IPhoneNumberParser phoneParser,
    IJwtTokenService tokenService,
    ISmsSender smsSender,
    IDevOtpStore devOtpStore,
    IAuditTrail auditTrail,
    ICurrentUser currentUser,
    TimeProvider clock,
    ILogger<BulkInviteMembersCommandHandler> logger) : ICommandHandler<BulkInviteMembersCommand, BulkInvitationResultDto>
{
    public async Task<Result<BulkInvitationResultDto>> Handle(BulkInviteMembersCommand request, CancellationToken cancellationToken)
    {
        var org = await tenancyStore.GetCurrentOrganizationAsync(cancellationToken);
        if (org is null || !org.CanCreateContent)
        {
            return Error.Forbidden(ErrorCodes.Organization.CannotCreateContent, "Organization cannot invite members in its current status.");
        }

        var seatQuota = await entitlements.CheckQuotaAsync(UsageMeterKey.Seats, request.Phones.Count, cancellationToken);
        if (!seatQuota.Allowed)
        {
            return Error.Forbidden(seatQuota.ErrorCode ?? ErrorCodes.Billing.PlanLimitReached, seatQuota.Message ?? "Seat limit reached.");
        }

        var role = await tenancyStore.FindRoleByCodeAsync(request.RoleCode.Trim(), cancellationToken);
        if (role is null || role.IsPlatformScope)
        {
            return Error.Validation(ErrorCodes.Validation.Failed, "Invalid role.");
        }

        var actor = await tenancyStore.GetMemberByUserIdAsync(currentUser.UserId!.Value, cancellationToken);
        if (actor is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Actor is not a member of this organization.");
        }

        var now = clock.GetUtcNow();
        var expiresAt = now.AddDays(request.ExpiresInDays);
        var batch = InvitationBatch.Start(actor.Id, request.TeamId, role.Id, request.Phones.Count);
        tenancyStore.AddInvitationBatch(batch);

        var seen = new HashSet<string>(StringComparer.Ordinal);
        var rows = new List<BulkInvitationRowResultDto>(request.Phones.Count);
        var toSend = new List<(string Phone, string Token)>();
        var invitedCount = 0;

        foreach (var raw in request.Phones)
        {
            if (!phoneParser.TryParseE164(raw, out var e164, out _))
            {
                rows.Add(new BulkInvitationRowResultDto(raw, null, "InvalidPhone", null));
                continue;
            }

            if (!seen.Add(e164) || await tenancyStore.HasPendingInvitationForPhoneAsync(e164, cancellationToken))
            {
                rows.Add(new BulkInvitationRowResultDto(raw, e164, "Duplicate", null));
                continue;
            }

            var existingUser = await tenancyStore.FindUserByPhoneAsync(e164, cancellationToken);
            if (existingUser is null)
            {
                existingUser = User.Invite(e164, e164);
                tenancyStore.AddUser(existingUser);
            }
            else if (await tenancyStore.GetMemberByUserIdAsync(existingUser.Id, cancellationToken) is { Status: not MembershipStatus.Removed })
            {
                rows.Add(new BulkInvitationRowResultDto(raw, e164, "AlreadyMember", null));
                continue;
            }

            var plainToken = tokenService.GenerateOpaqueToken();
            var tokenHash = tokenService.HashSecret(plainToken);
            var invitation = Invitation.Create(batch.Id, e164, request.TeamId, role.Id, tokenHash, actor.Id, expiresAt);
            tenancyStore.AddInvitation(invitation);

            var member = OrganizationMember.Add(existingUser.Id, role.Id, MembershipStatus.InvitePending, actor.Id);
            tenancyStore.AddMember(member);

            invitedCount++;
            toSend.Add((e164, plainToken));
            rows.Add(new BulkInvitationRowResultDto(raw, e164, "Invited", invitation.Id.Value));
        }

        auditTrail.Record(AuditCategory.Membership, "members.bulk_invited", "InvitationBatch", batch.Id.Value.ToString(), reason: $"Invited {invitedCount} of {request.Phones.Count}");
        await tenancyStore.SaveChangesAsync(cancellationToken);

        foreach (var (phone, token) in toSend)
        {
            var message = $"You have been invited to join {org.Name} on Cirvo. Token: {token}";
            devOtpStore.Record(phone, token, message);
            try
            {
                await smsSender.SendAsync(phone, message, cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Invitation SMS delivery failed");
            }
        }

        return new BulkInvitationResultDto(batch.Id.Value, invitedCount, request.Phones.Count - invitedCount, rows);
    }
}
