using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Auth;

internal sealed class LogoutAllCommandHandler(
    IAuthStore authStore,
    IRefreshTokenCookieStore cookieStore,
    ISessionValidator sessionValidator,
    ICurrentUser currentUser,
    TimeProvider clock) : ICommandHandler<LogoutAllCommand>
{
    public async Task<Result> Handle(LogoutAllCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId!.Value;
        var now = clock.GetUtcNow();
        var revokedIds = await authStore.RevokeAllSessionsForUserAsync(
            userId,
            now,
            "User logged out all sessions",
            revokedByUserId: userId,
            cancellationToken: cancellationToken);

        await authStore.SaveChangesAsync(cancellationToken);
        await sessionValidator.InvalidateSessionsAsync(revokedIds, cancellationToken);
        cookieStore.Clear();
        return Result.Success();
    }
}
