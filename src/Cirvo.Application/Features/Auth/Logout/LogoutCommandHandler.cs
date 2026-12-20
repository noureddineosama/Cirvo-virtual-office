using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Auth;

internal sealed class LogoutCommandHandler(
    IAuthStore authStore,
    IJwtTokenService tokenService,
    IRefreshTokenCookieStore cookieStore,
    ISessionValidator sessionValidator,
    ICurrentUser currentUser,
    TimeProvider clock) : ICommandHandler<LogoutCommand>
{
    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow();
        UserSessionId? sessionId = currentUser.SessionId;
        var rawRefreshToken = cookieStore.Read();

        if (sessionId is null && !string.IsNullOrWhiteSpace(rawRefreshToken))
        {
            var token = await authStore.FindRefreshTokenByHashAsync(tokenService.HashSecret(rawRefreshToken), cancellationToken);
            if (token?.Session is not null && token.Session.UserId == currentUser.UserId)
            {
                sessionId = token.SessionId;
            }
        }

        if (sessionId is not null)
        {
            var session = await authStore.FindSessionByIdAsync(sessionId.Value, cancellationToken);
            if (session is not null && session.UserId == currentUser.UserId)
            {
                session.Revoke(now, "User logged out", currentUser.UserId);
                foreach (var rt in session.RefreshTokens)
                {
                    rt.Revoke(now);
                }

                await authStore.SaveChangesAsync(cancellationToken);
                await sessionValidator.InvalidateSessionAsync(session.Id, cancellationToken);
            }
        }

        cookieStore.Clear();
        return Result.Success();
    }
}
