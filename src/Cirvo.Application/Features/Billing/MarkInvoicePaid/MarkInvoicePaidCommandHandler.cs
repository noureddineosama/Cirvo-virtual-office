using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Billing;

internal sealed class MarkInvoicePaidCommandHandler(
    IBillingStore store,
    IAuditTrail auditTrail,
    TimeProvider clock) : ICommandHandler<MarkInvoicePaidCommand, InvoiceDto>
{
    public async Task<Result<InvoiceDto>> Handle(MarkInvoicePaidCommand request, CancellationToken cancellationToken)
    {
        var invoice = await store.FindInvoiceByIdAsync(request.InvoiceId, cancellationToken);
        if (invoice is null)
        {
            return Error.NotFound(ErrorCodes.Billing.InvoiceNotFound, "Invoice not found.");
        }

        var now = clock.GetUtcNow();
        invoice.MarkPaid(now);

        // If the subscription was PastDue, settling the invoice restores Active status.
        var subscription = await store.GetCurrentSubscriptionAsync(cancellationToken);
        if (subscription is { Status: SubscriptionStatus.PastDue })
        {
            subscription.Activate(now, subscription.Interval);
            var org = await store.GetCurrentOrganizationAsync(cancellationToken);
            org?.Activate();
        }

        auditTrail.Record(
            AuditCategory.Billing,
            "billing.invoice_paid",
            "Invoice",
            invoice.Id.Value.ToString(),
            afterJson: System.Text.Json.JsonSerializer.Serialize(new { invoice.Number, PaidAt = invoice.PaidAt }));

        await store.SaveChangesAsync(cancellationToken);

        return new InvoiceDto(
            invoice.Id.Value,
            invoice.Number,
            invoice.PeriodStart,
            invoice.PeriodEnd,
            invoice.AmountMinor,
            invoice.Currency,
            invoice.Status.ToString(),
            invoice.IssuedAt,
            invoice.PaidAt);
    }
}
