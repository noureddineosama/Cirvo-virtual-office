using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Results;
using Microsoft.Extensions.Options;

namespace Cirvo.Application.Features.Auth;

internal sealed class ResetPasswordCommandHandler(
    IAuthStore authStore,
    IResetTokenStore resetTokenStore,
    IPasswordHasher passwordHasher,
    IRefreshTokenCookieStore cookieStore,
    IClientRequestContext clientContext,
    IRateLimiter rateLimiter,
    ISessionValidator sessionValidator,
    TimeProvider clock,
    IOptions<AuthPolicySettings> options) : ICommandHandler<ResetPasswordCommand>
{
    private readonly AuthPolicySettings _settings = options.Value;

    public async Task<Result> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var ipKey = string.IsNullOrWhiteSpace(clientContext.IpAddress) ? "unknown" : clientContext.IpAddress.Trim();
        var ipLimit = await rateLimiter.TryAcquireAsync(
            $"auth:reset:ip:{ipKey}",
            _settings.OtpRateLimitPerIp,
            TimeSpan.FromMinutes(_settings.OtpRateLimitWindowMinutes),
            cancellationToken);
        if (!ipLimit.Allowed)
        {
            var retry = ipLimit.RetryAfter is { } span ? Math.Max(1, (int)Math.Ceiling(span.TotalSeconds)) : 60;
            return Error.TooManyRequests(ErrorCodes.RateLimit.Exceeded, "Too many requests.", retry);
        }

        var payload = await resetTokenStore.ConsumeAsync(request.ResetToken, cancellationToken);
        if (payload is null)
        {
            return Error.Validation(ErrorCodes.Auth.ResetTokenInvalid, "Reset token is invalid or expired.");
        }

        var user = await authStore.FindUserByIdAsync(payload.UserId, cancellationToken);
        if (user is null)
        {
            return Error.Validation(ErrorCodes.Auth.ResetTokenInvalid, "Reset token is invalid or expired.");
        }

        var now = clock.GetUtcNow();
        var hash = passwordHasher.Hash(request.NewPassword);
        user.ChangePassword(hash, now);

        // Security requirement: revoke ALL active sessions on password reset.
        var revokedIds = await authStore.RevokeAllSessionsForUserAsync(
            user.Id,
            now,
            "Password reset",
            revokedByUserId: user.Id,
            cancellationToken: cancellationToken);

        await authStore.SaveChangesAsync(cancellationToken);
        await sessionValidator.InvalidateSessionsAsync(revokedIds, cancellationToken);
        cookieStore.Clear();

        return Result.Success();
    }
}
