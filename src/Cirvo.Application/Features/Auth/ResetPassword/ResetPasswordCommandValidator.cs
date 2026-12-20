using Cirvo.Domain.Identity;
using FluentValidation;

namespace Cirvo.Application.Features.Auth;

public sealed class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordCommandValidator()
    {
        RuleFor(x => x.ResetToken).NotEmpty().MaximumLength(256);
        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .Must(PasswordPolicy.IsSatisfied)
            .WithMessage($"Password must be between {PasswordPolicy.MinimumLength} and {PasswordPolicy.MaximumLength} characters.");
    }
}
