using Cirvo.Domain.Identity;
using FluentValidation;

namespace Cirvo.Application.Features.Auth;

public sealed class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(x => x.CurrentPassword).NotEmpty().MaximumLength(128);
        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .Must(PasswordPolicy.IsSatisfied)
            .WithMessage($"Password must be between {PasswordPolicy.MinimumLength} and {PasswordPolicy.MaximumLength} characters.");
    }
}
