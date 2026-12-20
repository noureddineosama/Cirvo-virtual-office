using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Auth;

internal sealed class ChangePasswordCommandHandler(
    IAuthStore authStore,
    IPasswordHasher passwordHasher,
    IRefreshTokenCookieStore cookieStore,
    ISessionValidator sessionValidator,
    ICurrentUser currentUser,
    TimeProvider clock) : ICommandHandler<ChangePasswordCommand>
{
    public async Task<Result> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await authStore.FindUserByIdAsync(currentUser.UserId!.Value, cancellationToken);
        if (user is null || string.IsNullOrWhiteSpace(user.PasswordHash) || !passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            return Error.Unauthorized(ErrorCodes.Auth.InvalidCredentials, "Current password is not correct.");
        }

        var now = clock.GetUtcNow();
        user.ChangePassword(passwordHasher.Hash(request.NewPassword), now);

        var revokedIds = await authStore.RevokeAllSessionsForUserAsync(
            user.Id,
            now,
            "Password changed",
            revokedByUserId: user.Id,
            cancellationToken: cancellationToken);

        await authStore.SaveChangesAsync(cancellationToken);
        await sessionValidator.InvalidateSessionsAsync(revokedIds, cancellationToken);
        cookieStore.Clear();
        return Result.Success();
    }
}
