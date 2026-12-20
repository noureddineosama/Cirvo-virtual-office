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

internal sealed class GetAccessLinkStatusQueryHandler(
    IWorkspaceStore store,
    IJwtTokenService tokenService,
    IClientRequestContext clientContext,
    IRateLimiter rateLimiter,
    TimeProvider clock) : IQueryHandler<GetAccessLinkStatusQuery, AccessLinkStatusDto>
{
    public async Task<Result<AccessLinkStatusDto>> Handle(GetAccessLinkStatusQuery request, CancellationToken cancellationToken)
    {
        var ipKey = string.IsNullOrWhiteSpace(clientContext.IpAddress) ? "unknown" : clientContext.IpAddress.Trim();
        var limit = await rateLimiter.TryAcquireAsync($"link:status:ip:{ipKey}", 60, TimeSpan.FromMinutes(1), cancellationToken);
        if (!limit.Allowed)
        {
            return Error.TooManyRequests(ErrorCodes.RateLimit.Exceeded, "Too many requests.", Math.Max(1, (int)Math.Ceiling(limit.RetryAfter.TotalSeconds)));
        }

        if (string.IsNullOrWhiteSpace(request.Token))
        {
            return Error.NotFound(ErrorCodes.Link.Invalid, "This link cannot be used.");
        }

        var link = await store.LookupAccessLinkByTokenHashAsync(tokenService.HashSecret(request.Token.Trim()), cancellationToken);
        if (link is null || !IsResolvedUsable(link, clock.GetUtcNow()))
        {
            // One neutral answer for unknown, expired, revoked, used, or capped links.
            return Error.NotFound(ErrorCodes.Link.Invalid, "This link cannot be used.");
        }

        return new AccessLinkStatusDto(link.Type.ToString(), link.WorkspaceId?.Value, link.RoomId?.Value, link.HostApprovalRequired, link.ExpiresAt);
    }

    internal static bool IsResolvedUsable(ResolvedAccessLink link, DateTimeOffset now) =>
        link.RevokedAt is null
        && link.ExpiresAt > now
        && (link.MaxUses is null || link.UseCount < link.MaxUses.Value)
        && !(link.Type == AccessLinkType.PasswordlessAccess && link.UsedAt is not null);
}
