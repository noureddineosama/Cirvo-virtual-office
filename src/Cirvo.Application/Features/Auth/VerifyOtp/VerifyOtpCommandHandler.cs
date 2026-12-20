using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Microsoft.Extensions.Options;

namespace Cirvo.Application.Features.Auth;

internal sealed class VerifyOtpCommandHandler(
    IAuthStore authStore,
    IPhoneNumberParser phoneParser,
    IJwtTokenService tokenService,
    IClientRequestContext clientContext,
    IResetTokenStore resetTokenStore,
    IRateLimiter rateLimiter,
    TimeProvider clock,
    IOptions<AuthPolicySettings> options) : ICommandHandler<VerifyOtpCommand, VerifyOtpResult>
{
    private readonly AuthPolicySettings _settings = options.Value;

    public async Task<Result<VerifyOtpResult>> Handle(VerifyOtpCommand request, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow();
        var window = TimeSpan.FromMinutes(_settings.OtpRateLimitWindowMinutes);

        var ipKey = string.IsNullOrWhiteSpace(clientContext.IpAddress) ? "unknown" : clientContext.IpAddress.Trim();
        var ipLimit = await rateLimiter.TryAcquireAsync($"auth:otp-verify:ip:{ipKey}", _settings.OtpRateLimitPerIp, window, cancellationToken);
        if (!ipLimit.Allowed)
        {
            var retry = ipLimit.RetryAfter is { } span ? Math.Max(1, (int)Math.Ceiling(span.TotalSeconds)) : 60;
            return Error.TooManyRequests(ErrorCodes.RateLimit.Exceeded, "Too many requests.", retry);
        }

        if (!phoneParser.TryParseE164(request.PhoneE164, out var phoneE164, out _))
        {
            return Error.Validation(ErrorCodes.Auth.OtpInvalid, "Invalid code.");
        }

        var challenge = await authStore.GetLatestActiveOtpAsync(phoneE164, OtpPurpose.PasswordReset, cancellationToken);
        if (challenge is null || challenge.UserId is null)
        {
            return Error.Validation(ErrorCodes.Auth.OtpInvalid, "Invalid code.");
        }

        if (challenge.IsExpired(now))
        {
            challenge.MarkExpired();
            await authStore.SaveChangesAsync(cancellationToken);
            return Error.Validation(ErrorCodes.Auth.OtpExpired, "Code expired.");
        }

        if (challenge.IsLocked)
        {
            return Error.Validation(ErrorCodes.Auth.OtpLocked, "Too many incorrect codes.");
        }

        if (!tokenService.VerifySecret(request.Code, challenge.CodeHash))
        {
            challenge.RecordFailedAttempt();
            await authStore.SaveChangesAsync(cancellationToken);
            return challenge.IsLocked
                ? Error.Validation(ErrorCodes.Auth.OtpLocked, "Too many incorrect codes.")
                : Error.Validation(ErrorCodes.Auth.OtpInvalid, "Invalid code.");
        }

        challenge.MarkVerified(now);
        await authStore.SaveChangesAsync(cancellationToken);

        var ttl = TimeSpan.FromMinutes(_settings.ResetTokenMinutes);
        var resetToken = await resetTokenStore.IssueAsync(challenge.UserId.Value, challenge.Id, ttl, cancellationToken);
        return new VerifyOtpResult(resetToken, now + ttl);
    }
}
