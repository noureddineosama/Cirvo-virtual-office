using FluentValidation;

namespace Cirvo.Application.Features.Auth;

public sealed class ForgotPasswordCommandValidator : AbstractValidator<ForgotPasswordCommand>
{
    public ForgotPasswordCommandValidator()
    {
        RuleFor(x => x.PhoneE164).NotEmpty().MaximumLength(32);
    }
}
