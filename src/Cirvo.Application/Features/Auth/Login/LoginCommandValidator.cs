using FluentValidation;

namespace Cirvo.Application.Features.Auth;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.PhoneE164).NotEmpty().MaximumLength(32);
        RuleFor(x => x.Password).NotEmpty().MaximumLength(128);
        RuleFor(x => x.TermsVersion).MaximumLength(32).When(x => x.TermsVersion is not null);
        RuleFor(x => x.PrivacyVersion).MaximumLength(32).When(x => x.PrivacyVersion is not null);
    }
}
