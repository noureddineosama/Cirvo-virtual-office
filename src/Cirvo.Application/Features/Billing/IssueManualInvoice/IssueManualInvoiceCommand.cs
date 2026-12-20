using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Billing;

public sealed record IssueManualInvoiceCommand(
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    long? OverrideAmountMinor = null) : ICommand<InvoiceDto>, IRequirePermission
{
    public string Permission => Permissions.BillingManage;
}
