using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Domain.Results;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Cirvo.Application.Features.Auth;

internal sealed class ForgotPasswordCommandHandler(
    IAuthStore authStore,
    IPhoneNumberParser phoneParser,
    IJwtTokenService tokenService,
    IClientRequestContext clientContext,
    IRateLimiter rateLimiter,
    ISmsSender smsSender,
    IDevOtpStore devOtpStore,
    TimeProvider clock,
    IOptions<AuthPolicySettings> options,
    ILogger<ForgotPasswordCommandHandler> logger) : ICommandHandler<ForgotPasswordCommand>
{
    private readonly AuthPolicySettings _settings = options.Value;

    public async Task<Result> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow();
        var window = TimeSpan.FromMinutes(_settings.OtpRateLimitWindowMinutes);
        var ipAddress = clientContext.IpAddress;
        var deviceFingerprint = !string.IsNullOrWhiteSpace(request.DeviceFingerprint)
            ? request.DeviceFingerprint
            : clientContext.DeviceFingerprint;

        var ipKey = string.IsNullOrWhiteSpace(ipAddress) ? "unknown" : ipAddress.Trim();
        var ipLimit = await rateLimiter.TryAcquireAsync($"auth:otp:ip:{ipKey}", _settings.OtpRateLimitPerIp, window, cancellationToken);
        if (!ipLimit.Allowed)
        {
            return RateLimitError(ipLimit.RetryAfter);
        }

        if (!string.IsNullOrWhiteSpace(deviceFingerprint))
        {
            var deviceHash = tokenService.HashSecret(deviceFingerprint.Trim());
            var deviceLimit = await rateLimiter.TryAcquireAsync($"auth:otp:dev:{deviceHash}", _settings.OtpRateLimitPerDevice, window, cancellationToken);
            if (!deviceLimit.Allowed)
            {
                return RateLimitError(deviceLimit.RetryAfter);
            }
        }

        if (!phoneParser.TryParseE164(request.PhoneE164, out var phoneE164, out _))
        {
            // Never enumerate or leak phone existence; forgot always returns 202.
            return Result.Success();
        }

        var cooldown = await rateLimiter.TryAcquireAsync(
            $"auth:otp:cooldown:{phoneE164}",
            limit: 1,
            TimeSpan.FromSeconds(_settings.OtpResendCooldownSeconds),
            cancellationToken);
        if (!cooldown.Allowed)
        {
            return RateLimitError(cooldown.RetryAfter);
        }

        var phoneLimit = await rateLimiter.TryAcquireAsync($"auth:otp:phone:{phoneE164}", _settings.OtpRateLimitPerPhone, window, cancellationToken);
        if (!phoneLimit.Allowed)
        {
            return RateLimitError(phoneLimit.RetryAfter);
        }

        var user = await authStore.FindUserByPhoneAsync(phoneE164, cancellationToken);
        if (user is null || user.Status == UserStatus.Disabled)
        {
            // Silent success -> HTTP 202 Accepted (no phone enumeration).
            return Result.Success();
        }

        var code = tokenService.GenerateOtpCode();
        var codeHash = tokenService.HashSecret(code);
        var challenge = OtpChallenge.Issue(
            user.Id,
            phoneE164,
            OtpPurpose.PasswordReset,
            codeHash,
            _settings.OtpMaxAttempts,
            now,
            TimeSpan.FromMinutes(_settings.OtpTtlMinutes),
            deviceId: null,
            ipAddress: ipAddress);

        authStore.AddOtpChallenge(challenge);
        await authStore.SaveChangesAsync(cancellationToken);

        var message = $"Your Cirvo verification code is {code}. It expires in {_settings.OtpTtlMinutes} minutes.";
        devOtpStore.Record(phoneE164, code, message);

        try
        {
            await smsSender.SendAsync(phoneE164, message, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Circuit breaker or provider outage must never reveal user existence or crash the endpoint.
            logger.LogWarning(ex, "SMS delivery failed for password reset challenge {ChallengeId}", challenge.Id);
        }

        return Result.Success();
    }

    private static Error RateLimitError(TimeSpan? retryAfter) =>
        Error.TooManyRequests(
            ErrorCodes.RateLimit.Exceeded,
            "Too many requests.",
            retryAfter is { } span ? Math.Max(1, (int)Math.Ceiling(span.TotalSeconds)) : 60);
}
