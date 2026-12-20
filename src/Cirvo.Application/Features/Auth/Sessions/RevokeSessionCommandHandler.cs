using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Auth;

internal sealed class RevokeSessionCommandHandler(
    IAuthStore authStore,
    ISessionValidator sessionValidator,
    ICurrentUser currentUser,
    TimeProvider clock) : ICommandHandler<RevokeSessionCommand>
{
    public async Task<Result> Handle(RevokeSessionCommand request, CancellationToken cancellationToken)
    {
        var session = await authStore.FindSessionByIdAsync(request.SessionId, cancellationToken);
        if (session is null || session.UserId != currentUser.UserId)
        {
            return Error.NotFound(ErrorCodes.Auth.SessionNotFound, "Session not found.");
        }

        var now = clock.GetUtcNow();
        session.Revoke(now, "Revoked by user", currentUser.UserId);
        foreach (var rt in session.RefreshTokens)
        {
            rt.Revoke(now);
        }

        await authStore.SaveChangesAsync(cancellationToken);
        await sessionValidator.InvalidateSessionAsync(session.Id, cancellationToken);
        return Result.Success();
    }
}
