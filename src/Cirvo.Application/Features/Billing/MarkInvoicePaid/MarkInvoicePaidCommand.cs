using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Features.Billing;

public sealed record MarkInvoicePaidCommand(InvoiceId InvoiceId) : ICommand<InvoiceDto>, IRequirePermission
{
    public string Permission => Permissions.BillingManage;
}
