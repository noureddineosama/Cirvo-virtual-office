using FluentValidation;

namespace Cirvo.Application.Features.Billing;

public sealed class TransitionSubscriptionStatusCommandValidator : AbstractValidator<TransitionSubscriptionStatusCommand>
{
    public TransitionSubscriptionStatusCommandValidator()
    {
        RuleFor(x => x.TargetStatus).IsInEnum();
        RuleFor(x => x.GracePeriodDays).InclusiveBetween(1, 30).When(x => x.GracePeriodDays.HasValue);
        RuleFor(x => x.Reason).MaximumLength(500);
    }
}
