using FluentValidation;

namespace Cirvo.Application.Features.Members;

public sealed class AdminChangeMemberPhoneCommandValidator : AbstractValidator<AdminChangeMemberPhoneCommand>
{
    public AdminChangeMemberPhoneCommandValidator()
    {
        RuleFor(x => x.NewPhoneE164).NotEmpty().MaximumLength(32);
        RuleFor(x => x.Reason)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(500);
    }
}
