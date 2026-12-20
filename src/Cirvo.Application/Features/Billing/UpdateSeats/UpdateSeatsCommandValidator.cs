using FluentValidation;

namespace Cirvo.Application.Features.Billing;

public sealed class UpdateSeatsCommandValidator : AbstractValidator<UpdateSeatsCommand>
{
    public UpdateSeatsCommandValidator()
    {
        RuleFor(x => x.Seats).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100_000);
    }
}
