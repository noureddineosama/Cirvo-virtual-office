using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Domain.Results;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Cirvo.Application.Features.Auth;

internal sealed class RequestPhoneChangeOtpCommandHandler(
    IAuthStore authStore,
    IPasswordHasher passwordHasher,
    IPhoneNumberParser phoneParser,
    IJwtTokenService tokenService,
    IClientRequestContext clientContext,
    IRateLimiter rateLimiter,
    ISmsSender smsSender,
    IDevOtpStore devOtpStore,
    ICurrentUser currentUser,
    TimeProvider clock,
    IOptions<AuthPolicySettings> options,
    ILogger<RequestPhoneChangeOtpCommandHandler> logger) : ICommandHandler<RequestPhoneChangeOtpCommand>
{
    private readonly AuthPolicySettings _settings = options.Value;

    public async Task<Result> Handle(RequestPhoneChangeOtpCommand request, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow();
        var window = TimeSpan.FromMinutes(_settings.OtpRateLimitWindowMinutes);
        var userId = currentUser.UserId!.Value;

        var user = await authStore.FindUserByIdAsync(userId, cancellationToken);
        if (user is null || string.IsNullOrWhiteSpace(user.PasswordHash) || !passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            return Error.Unauthorized(ErrorCodes.Auth.InvalidCredentials, "Current password is not correct.");
        }

        if (!phoneParser.TryParseE164(request.NewPhoneE164, out var newPhone, out _))
        {
            return Error.Validation(ErrorCodes.Validation.Failed, "Phone number must be valid E.164.", new Dictionary<string, string[]>
            {
                ["newPhoneE164"] = ["Phone number must be a valid E.164 number."]
            });
        }

        var cooldown = await rateLimiter.TryAcquireAsync($"auth:phone-change:cooldown:{newPhone}", 1, TimeSpan.FromSeconds(_settings.OtpResendCooldownSeconds), cancellationToken);
        if (!cooldown.Allowed)
        {
            var retry = cooldown.RetryAfter is { } span ? Math.Max(1, (int)Math.Ceiling(span.TotalSeconds)) : _settings.OtpResendCooldownSeconds;
            return Error.TooManyRequests(ErrorCodes.RateLimit.Exceeded, "Too many requests.", retry);
        }

        var phoneLimit = await rateLimiter.TryAcquireAsync($"auth:phone-change:phone:{newPhone}", _settings.OtpRateLimitPerPhone, window, cancellationToken);
        if (!phoneLimit.Allowed)
        {
            var retry = phoneLimit.RetryAfter is { } span ? Math.Max(1, (int)Math.Ceiling(span.TotalSeconds)) : 60;
            return Error.TooManyRequests(ErrorCodes.RateLimit.Exceeded, "Too many requests.", retry);
        }

        if (await authStore.PhoneExistsAsync(newPhone, excludingUserId: user.Id, cancellationToken))
        {
            return Error.Conflict(ErrorCodes.Auth.PhoneInUse, "Phone number cannot be used.");
        }

        var code = tokenService.GenerateOtpCode();
        var challenge = OtpChallenge.Issue(
            user.Id,
            newPhone,
            OtpPurpose.PhoneChange,
            tokenService.HashSecret(code),
            _settings.OtpMaxAttempts,
            now,
            TimeSpan.FromMinutes(_settings.OtpTtlMinutes),
            ipAddress: clientContext.IpAddress);

        authStore.AddOtpChallenge(challenge);
        await authStore.SaveChangesAsync(cancellationToken);

        var message = $"Your Cirvo phone-change code is {code}. It expires in {_settings.OtpTtlMinutes} minutes.";
        devOtpStore.Record(newPhone, code, message);

        try
        {
            await smsSender.SendAsync(newPhone, message, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "SMS delivery failed for phone change challenge {ChallengeId}", challenge.Id);
        }

        return Result.Success();
    }
}
