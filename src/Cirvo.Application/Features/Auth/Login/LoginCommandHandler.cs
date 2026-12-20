using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Domain.Results;
using Microsoft.Extensions.Options;

namespace Cirvo.Application.Features.Auth;

internal sealed class LoginCommandHandler(
    IAuthStore authStore,
    IPasswordHasher passwordHasher,
    IPhoneNumberParser phoneParser,
    IJwtTokenService tokenService,
    IRefreshTokenCookieStore cookieStore,
    IClientRequestContext clientContext,
    IRateLimiter rateLimiter,
    TimeProvider clock,
    IOptions<AuthPolicySettings> options) : ICommandHandler<LoginCommand, LoginResult>
{
    private readonly AuthPolicySettings _settings = options.Value;

    public async Task<Result<LoginResult>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow();
        var window = TimeSpan.FromMinutes(_settings.LoginRateLimitWindowMinutes);
        var ipAddress = clientContext.IpAddress;
        var userAgent = clientContext.UserAgent;
        var deviceFingerprint = !string.IsNullOrWhiteSpace(request.DeviceFingerprint)
            ? request.DeviceFingerprint
            : clientContext.DeviceFingerprint;

        var ipKey = string.IsNullOrWhiteSpace(ipAddress) ? "unknown" : ipAddress.Trim();
        var ipLimit = await rateLimiter.TryAcquireAsync($"auth:login:ip:{ipKey}", _settings.LoginRateLimitPerIp, window, cancellationToken);
        if (!ipLimit.Allowed)
        {
            return RateLimitError(ipLimit.RetryAfter);
        }

        string? deviceHash = null;
        if (!string.IsNullOrWhiteSpace(deviceFingerprint))
        {
            deviceHash = tokenService.HashSecret(deviceFingerprint.Trim());
            var deviceLimit = await rateLimiter.TryAcquireAsync($"auth:login:dev:{deviceHash}", _settings.LoginRateLimitPerDevice, window, cancellationToken);
            if (!deviceLimit.Allowed)
            {
                return RateLimitError(deviceLimit.RetryAfter);
            }
        }

        if (!phoneParser.TryParseE164(request.PhoneE164, out var phoneE164, out _))
        {
            // Keep timing and response shape consistent with unknown phone.
            passwordHasher.VerifyDummy(request.Password);
            return Error.Unauthorized(ErrorCodes.Auth.InvalidCredentials, "Invalid credentials.");
        }

        var phoneLimit = await rateLimiter.TryAcquireAsync($"auth:login:phone:{phoneE164}", _settings.LoginRateLimitPerPhone, window, cancellationToken);
        if (!phoneLimit.Allowed)
        {
            authStore.AddLoginAttempt(LoginAttempt.Record(phoneE164, null, ipAddress, false, LoginFailureReason.RateLimited, now));
            await authStore.SaveChangesAsync(cancellationToken);
            return RateLimitError(phoneLimit.RetryAfter);
        }

        var user = await authStore.FindUserByPhoneAsync(phoneE164, cancellationToken);
        if (user is null || string.IsNullOrWhiteSpace(user.PasswordHash))
        {
            passwordHasher.VerifyDummy(request.Password);
            authStore.AddLoginAttempt(LoginAttempt.Record(phoneE164, null, ipAddress, false, LoginFailureReason.UnknownPhone, now));
            await authStore.SaveChangesAsync(cancellationToken);
            return Error.Unauthorized(ErrorCodes.Auth.InvalidCredentials, "Invalid credentials.");
        }

        if (user.IsLocked(now))
        {
            passwordHasher.VerifyDummy(request.Password);
            authStore.AddLoginAttempt(LoginAttempt.Record(phoneE164, null, ipAddress, false, LoginFailureReason.Locked, now));
            await authStore.SaveChangesAsync(cancellationToken);
            var retrySeconds = Math.Max(1, (int)Math.Ceiling((user.LockedUntil!.Value - now).TotalSeconds));
            return Error.TooManyRequests(ErrorCodes.Auth.TooManyAttempts, "Too many attempts.", retrySeconds);
        }

        if (!passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            authStore.AddLoginAttempt(LoginAttempt.Record(phoneE164, null, ipAddress, false, LoginFailureReason.WrongPassword, now));
            var recentFailures = await authStore.CountRecentFailedLoginsAsync(phoneE164, now - window, cancellationToken) + 1;
            if (recentFailures >= _settings.AccountLockoutThreshold)
            {
                user.LockUntil(now.AddMinutes(_settings.AccountLockoutMinutes));
            }

            await authStore.SaveChangesAsync(cancellationToken);
            return Error.Unauthorized(ErrorCodes.Auth.InvalidCredentials, "Invalid credentials.");
        }

        // Credentials are verified. Only now may we reveal organization-level states.
        if (user.Status != UserStatus.Active)
        {
            authStore.AddLoginAttempt(LoginAttempt.Record(phoneE164, null, ipAddress, false, LoginFailureReason.Disabled, now));
            await authStore.SaveChangesAsync(cancellationToken);
            return Error.Unauthorized(ErrorCodes.Auth.InvalidCredentials, "Invalid credentials.");
        }

        var membership = await authStore.GetActiveMembershipAsync(user.Id, cancellationToken);
        OrganizationId? organizationId = null;
        IReadOnlyList<string> permissions = [];

        if (membership is not null)
        {
            var organization = await authStore.FindOrganizationByIdAsync(membership.OrganizationId, cancellationToken);
            if (organization is not null)
            {
                if (organization.Status == OrganizationStatus.PendingApproval)
                {
                    authStore.AddLoginAttempt(LoginAttempt.Record(phoneE164, null, ipAddress, false, LoginFailureReason.OrganizationPending, now));
                    await authStore.SaveChangesAsync(cancellationToken);
                    return Error.Forbidden(ErrorCodes.Organization.PendingApproval, "Organization is pending approval.");
                }

                if (organization.Status == OrganizationStatus.Rejected)
                {
                    authStore.AddLoginAttempt(LoginAttempt.Record(phoneE164, null, ipAddress, false, LoginFailureReason.OrganizationRejected, now));
                    await authStore.SaveChangesAsync(cancellationToken);
                    return Error.Forbidden(ErrorCodes.Organization.Rejected, "Organization registration was rejected.");
                }

                if (organization.Status is OrganizationStatus.Suspended or OrganizationStatus.Deleted)
                {
                    authStore.AddLoginAttempt(LoginAttempt.Record(phoneE164, null, ipAddress, false, LoginFailureReason.Disabled, now));
                    await authStore.SaveChangesAsync(cancellationToken);
                    return Error.Forbidden(ErrorCodes.Organization.Suspended, "Organization is suspended.");
                }
            }

            if (membership.MembershipStatus != MembershipStatus.Active)
            {
                authStore.AddLoginAttempt(LoginAttempt.Record(phoneE164, null, ipAddress, false, LoginFailureReason.Disabled, now));
                await authStore.SaveChangesAsync(cancellationToken);
                return Error.Unauthorized(ErrorCodes.Auth.InvalidCredentials, "Invalid credentials.");
            }

            organizationId = membership.OrganizationId;
            permissions = await authStore.GetRolePermissionsAsync(membership.RoleId, cancellationToken);
        }

        if (!string.IsNullOrWhiteSpace(request.TermsVersion) && !string.IsNullOrWhiteSpace(request.PrivacyVersion))
        {
            user.AcceptTerms(request.TermsVersion, request.PrivacyVersion, now, ipAddress);
        }

        user.ClearLockout();

        Device? device = null;
        if (deviceHash is not null)
        {
            device = await authStore.UpsertDeviceAsync(user.Id, deviceHash, request.DeviceLabel, now, cancellationToken);
        }

        var refreshExpiresAt = now.AddDays(_settings.RefreshTokenDays);
        var session = UserSession.Start(user.Id, organizationId, device?.Id, userAgent, ipAddress, now, refreshExpiresAt);
        var refreshTokenPlain = tokenService.GenerateOpaqueToken();
        var refreshTokenHash = tokenService.HashSecret(refreshTokenPlain);
        var refreshToken = RefreshToken.Issue(session.Id, Guid.CreateVersion7(), refreshTokenHash, now, refreshExpiresAt);

        authStore.AddSession(session);
        authStore.AddRefreshToken(refreshToken);
        authStore.AddLoginAttempt(LoginAttempt.Record(phoneE164, device?.Id, ipAddress, true, LoginFailureReason.None, now));
        await authStore.SaveChangesAsync(cancellationToken);

        var accessToken = tokenService.IssueAccessToken(new AccessTokenSubject(user.Id, session.Id, organizationId, permissions));
        cookieStore.Write(refreshTokenPlain, refreshExpiresAt);

        return new LoginResult(
            accessToken.Token,
            accessToken.ExpiresAt,
            accessToken.ExpiresInSeconds,
            session.Id);
    }

    private static Error RateLimitError(TimeSpan? retryAfter) =>
        Error.TooManyRequests(
            ErrorCodes.RateLimit.Exceeded,
            "Too many requests.",
            retryAfter is { } span ? Math.Max(1, (int)Math.Ceiling(span.TotalSeconds)) : 60);
}
