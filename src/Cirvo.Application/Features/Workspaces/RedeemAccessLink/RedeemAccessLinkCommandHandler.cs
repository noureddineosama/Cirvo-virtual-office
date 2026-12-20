using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Workspaces.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

internal sealed class RedeemAccessLinkCommandHandler(
    IWorkspaceStore store,
    IJwtTokenService tokenService,
    ICurrentUser currentUser,
    ITenantContext tenantContext,
    IClientRequestContext clientContext,
    IRateLimiter rateLimiter,
    TimeProvider clock) : ICommandHandler<RedeemAccessLinkCommand, RedeemAccessLinkResultDto>
{
    public async Task<Result<RedeemAccessLinkResultDto>> Handle(RedeemAccessLinkCommand request, CancellationToken cancellationToken)
    {
        var ipKey = string.IsNullOrWhiteSpace(clientContext.IpAddress) ? "unknown" : clientContext.IpAddress.Trim();
        var limit = await rateLimiter.TryAcquireAsync($"link:redeem:ip:{ipKey}", 30, TimeSpan.FromMinutes(1), cancellationToken);
        if (!limit.Allowed)
        {
            return Error.TooManyRequests(ErrorCodes.RateLimit.Exceeded, "Too many requests.", Math.Max(1, (int)Math.Ceiling(limit.RetryAfter.TotalSeconds)));
        }

        var now = clock.GetUtcNow();
        var link = await store.LookupAccessLinkByTokenHashAsync(tokenService.HashSecret(request.Token.Trim()), cancellationToken);
        if (link is null || !GetAccessLinkStatusQueryHandler.IsResolvedUsable(link, now))
        {
            return Error.NotFound(ErrorCodes.Link.Invalid, "This link cannot be used.");
        }

        // Private workspace links ONLY locate the workspace; authentication and membership are strictly enforced.
        if (link.Type == AccessLinkType.PrivateWorkspace)
        {
            if (!currentUser.IsAuthenticated)
            {
                return Error.Unauthorized(ErrorCodes.Auth.Unauthenticated, "Sign in to open a private workspace link.");
            }

            if (!tenantContext.IsResolved || tenantContext.TenantId!.Value.Value != link.OrganizationId.Value)
            {
                return Error.Forbidden(ErrorCodes.Auth.Forbidden, "You are not a member of this workspace's organization.");
            }

            await store.RecordLinkUsageAsync(link.OrganizationId, link.LinkId, AccessLinkOutcome.Admitted, currentUser.UserId, clientContext.IpAddress, clientContext.UserAgent, now, cancellationToken);
            return new RedeemAccessLinkResultDto(link.Type.ToString(), link.OrganizationId.Value, link.WorkspaceId?.Value, link.RoomId?.Value, false, null, null, null, link.ExpiresAt);
        }

        // Atomic single-use / cap enforcement under concurrency.
        var consumed = await store.TryConsumeAccessLinkAtomicallyAsync(link.OrganizationId, link.LinkId, now, cancellationToken);
        if (!consumed)
        {
            return Error.NotFound(ErrorCodes.Link.Invalid, "This link cannot be used.");
        }

        if (link.Type == AccessLinkType.PublicGuest)
        {
            var displayName = string.IsNullOrWhiteSpace(request.GuestDisplayName) ? "Guest" : request.GuestDisplayName.Trim();
            var admission = await store.AdmitGuestThroughLinkAsync(link, displayName, clientContext.IpAddress, clientContext.UserAgent, now, cancellationToken);

            // Restricted guest token: ONLY guest.enter permission, never student/mentor permissions!
            var guestJwt = tokenService.IssueAccessToken(new AccessTokenSubject(
                new UserId(admission.GuestIdentityId.Value),
                UserSessionId.New(),
                link.OrganizationId,
                [Permissions.GuestEnter]));

            return new RedeemAccessLinkResultDto(
                link.Type.ToString(),
                link.OrganizationId.Value,
                link.WorkspaceId?.Value,
                link.RoomId?.Value,
                admission.AwaitingApproval,
                admission.GuestIdentityId.Value,
                admission.JoinRequestId?.Value,
                admission.AwaitingApproval ? null : guestJwt.Token,
                admission.ExpiresAt);
        }

        // PasswordlessAccess (single-use, <= 15 min)
        await store.RecordLinkUsageAsync(link.OrganizationId, link.LinkId, AccessLinkOutcome.Admitted, link.BoundUserId, clientContext.IpAddress, clientContext.UserAgent, now, cancellationToken);
        return new RedeemAccessLinkResultDto(link.Type.ToString(), link.OrganizationId.Value, link.WorkspaceId?.Value, link.RoomId?.Value, false, null, null, null, link.ExpiresAt);
    }
}
