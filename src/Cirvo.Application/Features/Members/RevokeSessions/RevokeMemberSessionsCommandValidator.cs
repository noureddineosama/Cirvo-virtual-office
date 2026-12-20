using FluentValidation;

namespace Cirvo.Application.Features.Members;

public sealed class RevokeMemberSessionsCommandValidator : AbstractValidator<RevokeMemberSessionsCommand>
{
    public RevokeMemberSessionsCommandValidator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(500);
    }
}
