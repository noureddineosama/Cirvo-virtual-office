using FluentValidation;

namespace Cirvo.Application.Features.Billing;

public sealed class IssueManualInvoiceCommandValidator : AbstractValidator<IssueManualInvoiceCommand>
{
    public IssueManualInvoiceCommandValidator()
    {
        RuleFor(x => x.PeriodEnd).GreaterThanOrEqualTo(x => x.PeriodStart);
        RuleFor(x => x.OverrideAmountMinor).GreaterThanOrEqualTo(0).When(x => x.OverrideAmountMinor.HasValue);
    }
}
