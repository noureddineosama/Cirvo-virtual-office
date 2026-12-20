using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Domain.Results;
using Microsoft.Extensions.Options;

namespace Cirvo.Application.Features.Auth;

internal sealed class RefreshTokenCommandHandler(
    IAuthStore authStore,
    IJwtTokenService tokenService,
    IRefreshTokenCookieStore cookieStore,
    IClientRequestContext clientContext,
    IRateLimiter rateLimiter,
    ISessionValidator sessionValidator,
    TimeProvider clock,
    IOptions<AuthPolicySettings> options) : ICommandHandler<RefreshTokenCommand, LoginResult>
{
    private readonly AuthPolicySettings _settings = options.Value;

    public async Task<Result<LoginResult>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var ipKey = string.IsNullOrWhiteSpace(clientContext.IpAddress) ? "unknown" : clientContext.IpAddress.Trim();
        var ipLimit = await rateLimiter.TryAcquireAsync(
            $"auth:refresh:ip:{ipKey}",
            _settings.LoginRateLimitPerIp,
            TimeSpan.FromMinutes(_settings.LoginRateLimitWindowMinutes),
            cancellationToken);
        if (!ipLimit.Allowed)
        {
            var retry = ipLimit.RetryAfter is { } span ? Math.Max(1, (int)Math.Ceiling(span.TotalSeconds)) : 60;
            return Error.TooManyRequests(ErrorCodes.RateLimit.Exceeded, "Too many requests.", retry);
        }

        var rawRefreshToken = cookieStore.Read();
        if (string.IsNullOrWhiteSpace(rawRefreshToken))
        {
            cookieStore.Clear();
            return Error.Unauthorized(ErrorCodes.Auth.SessionExpired, "Session expired.");
        }

        var now = clock.GetUtcNow();
        var tokenHash = tokenService.HashSecret(rawRefreshToken);
        var existing = await authStore.FindRefreshTokenByHashAsync(tokenHash, cancellationToken);
        if (existing?.Session is null || existing.Session.User is null)
        {
            cookieStore.Clear();
            return Error.Unauthorized(ErrorCodes.Auth.SessionExpired, "Session expired.");
        }

        var session = existing.Session;
        var user = session.User;

        // Reuse detection: any presentation of an already-spent or revoked refresh token compromises the entire family.
        if (existing.IsReuseCompromise)
        {
            var family = await authStore.GetRefreshTokensByFamilyAsync(existing.FamilyId, cancellationToken);
            foreach (var memberToken in family)
            {
                memberToken.Revoke(now);
            }

            session.Revoke(now, "Refresh token reuse detected");
            await authStore.SaveChangesAsync(cancellationToken);
            await sessionValidator.InvalidateSessionAsync(session.Id, cancellationToken);
            cookieStore.Clear();
            return Error.Unauthorized(ErrorCodes.Auth.SessionExpired, "Session expired.");
        }

        if (existing.IsExpired(now) || !session.IsActive(now))
        {
            existing.Revoke(now);
            session.Revoke(now, "Session expired");
            await authStore.SaveChangesAsync(cancellationToken);
            await sessionValidator.InvalidateSessionAsync(session.Id, cancellationToken);
            cookieStore.Clear();
            return Error.Unauthorized(ErrorCodes.Auth.SessionExpired, "Session expired.");
        }

        if (user.Status != UserStatus.Active)
        {
            existing.Revoke(now);
            session.Revoke(now, "User disabled");
            await authStore.SaveChangesAsync(cancellationToken);
            await sessionValidator.InvalidateSessionAsync(session.Id, cancellationToken);
            cookieStore.Clear();
            return Error.Unauthorized(ErrorCodes.Auth.SessionExpired, "Session expired.");
        }

        var membership = await authStore.GetActiveMembershipAsync(user.Id, cancellationToken);
        var idleTimeoutMinutes = membership?.SessionTimeoutMinutes ?? _settings.DefaultIdleTimeoutMinutes;
        if (idleTimeoutMinutes <= 0)
        {
            idleTimeoutMinutes = _settings.DefaultIdleTimeoutMinutes;
        }

        if (session.IsIdleExpired(now, TimeSpan.FromMinutes(idleTimeoutMinutes)))
        {
            existing.Revoke(now);
            session.Revoke(now, "Idle timeout exceeded");
            await authStore.SaveChangesAsync(cancellationToken);
            await sessionValidator.InvalidateSessionAsync(session.Id, cancellationToken);
            cookieStore.Clear();
            return Error.Unauthorized(ErrorCodes.Auth.SessionExpired, "Session expired.");
        }

        OrganizationId? organizationId = null;
        IReadOnlyList<string> permissions = [];
        if (membership is not null)
        {
            var organization = await authStore.FindOrganizationByIdAsync(membership.OrganizationId, cancellationToken);
            if (organization is not null && organization.Status is not (OrganizationStatus.Active or OrganizationStatus.Trial))
            {
                existing.Revoke(now);
                session.Revoke(now, "Organization is not active");
                await authStore.SaveChangesAsync(cancellationToken);
                await sessionValidator.InvalidateSessionAsync(session.Id, cancellationToken);
                return Error.Unauthorized(ErrorCodes.Auth.SessionExpired, "Session expired.");
            }

            if (membership.MembershipStatus != MembershipStatus.Active)
            {
                existing.Revoke(now);
                session.Revoke(now, "Membership is not active");
                await authStore.SaveChangesAsync(cancellationToken);
                await sessionValidator.InvalidateSessionAsync(session.Id, cancellationToken);
                return Error.Unauthorized(ErrorCodes.Auth.SessionExpired, "Session expired.");
            }

            organizationId = membership.OrganizationId;
            permissions = await authStore.GetRolePermissionsAsync(membership.RoleId, cancellationToken);
        }

        // Rotate token inside the same family.
        var nextRefreshPlain = tokenService.GenerateOpaqueToken();
        var nextRefreshHash = tokenService.HashSecret(nextRefreshPlain);
        var nextExpiresAt = now.AddDays(_settings.RefreshTokenDays);
        var replacement = RefreshToken.Issue(session.Id, existing.FamilyId, nextRefreshHash, now, nextExpiresAt);

        existing.MarkUsed(now, replacement.Id);
        session.Touch(now);
        authStore.AddRefreshToken(replacement);
        await authStore.SaveChangesAsync(cancellationToken);

        var accessToken = tokenService.IssueAccessToken(new AccessTokenSubject(user.Id, session.Id, organizationId, permissions));
        cookieStore.Write(nextRefreshPlain, nextExpiresAt);

        return new LoginResult(
            accessToken.Token,
            accessToken.ExpiresAt,
            accessToken.ExpiresInSeconds,
            session.Id);
    }
}
