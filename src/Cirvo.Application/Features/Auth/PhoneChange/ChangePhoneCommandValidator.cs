using FluentValidation;

namespace Cirvo.Application.Features.Auth;

public sealed class ChangePhoneCommandValidator : AbstractValidator<ChangePhoneCommand>
{
    public ChangePhoneCommandValidator()
    {
        RuleFor(x => x.NewPhoneE164).NotEmpty().MaximumLength(32);
        RuleFor(x => x.CurrentPassword).NotEmpty().MaximumLength(128);
        RuleFor(x => x.OtpCode).NotEmpty().Length(6).Matches("^[0-9]{6}$");
    }
}
