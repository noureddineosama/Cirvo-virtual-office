using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Auth;

internal sealed class ChangePhoneCommandHandler(
    IAuthStore authStore,
    IPasswordHasher passwordHasher,
    IPhoneNumberParser phoneParser,
    IJwtTokenService tokenService,
    ICurrentUser currentUser,
    TimeProvider clock) : ICommandHandler<ChangePhoneCommand>
{
    public async Task<Result> Handle(ChangePhoneCommand request, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow();
        var user = await authStore.FindUserByIdAsync(currentUser.UserId!.Value, cancellationToken);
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

        var challenge = await authStore.GetLatestActiveOtpAsync(newPhone, OtpPurpose.PhoneChange, cancellationToken);
        if (challenge is null || challenge.UserId != user.Id)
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

        if (!tokenService.VerifySecret(request.OtpCode, challenge.CodeHash))
        {
            challenge.RecordFailedAttempt();
            await authStore.SaveChangesAsync(cancellationToken);
            return challenge.IsLocked
                ? Error.Validation(ErrorCodes.Auth.OtpLocked, "Too many incorrect codes.")
                : Error.Validation(ErrorCodes.Auth.OtpInvalid, "Invalid code.");
        }

        if (await authStore.PhoneExistsAsync(newPhone, excludingUserId: user.Id, cancellationToken))
        {
            return Error.Conflict(ErrorCodes.Auth.PhoneInUse, "Phone number cannot be used.");
        }

        challenge.MarkVerified(now);
        user.ChangePhone(newPhone, now);
        await authStore.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
