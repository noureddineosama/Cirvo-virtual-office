using FluentValidation;

namespace Cirvo.Application.Features.Billing;

public sealed class ChangePlanCommandValidator : AbstractValidator<ChangePlanCommand>
{
    public ChangePlanCommandValidator()
    {
        RuleFor(x => x.PlanCode).NotEmpty().MaximumLength(64);
    }
}
