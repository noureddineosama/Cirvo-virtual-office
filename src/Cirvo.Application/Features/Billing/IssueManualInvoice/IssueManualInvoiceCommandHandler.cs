using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Billing.Entities;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Billing;

internal sealed class IssueManualInvoiceCommandHandler(
    IBillingStore store,
    IBillingProvider billingProvider,
    IAuditTrail auditTrail,
    TimeProvider clock) : ICommandHandler<IssueManualInvoiceCommand, InvoiceDto>
{
    public async Task<Result<InvoiceDto>> Handle(IssueManualInvoiceCommand request, CancellationToken cancellationToken)
    {
        var subscription = await store.GetCurrentSubscriptionAsync(cancellationToken);
        if (subscription is null)
        {
            return Error.NotFound(ErrorCodes.Billing.SubscriptionNotFound, "Subscription not found.");
        }

        var plan = await store.FindPlanByIdAsync(subscription.PlanId, cancellationToken);
        if (plan is null)
        {
            return Error.NotFound(ErrorCodes.Billing.PlanNotFound, "Plan not found.");
        }

        var now = clock.GetUtcNow();
        var number = await billingProvider.CreateManualInvoiceNumberAsync(now, cancellationToken);
        var amountMinor = request.OverrideAmountMinor ?? (plan.PricePerSeatMinor * subscription.Seats);
        var status = amountMinor == 0 ? InvoiceStatus.Paid : InvoiceStatus.Open;

        var invoice = Invoice.Issue(
            subscription.Id,
            number,
            request.PeriodStart,
            request.PeriodEnd,
            amountMinor,
            plan.Currency,
            status,
            now);

        if (status == InvoiceStatus.Paid)
        {
            invoice.MarkPaid(now);
        }

        store.AddInvoice(invoice);
        auditTrail.Record(
            AuditCategory.Billing,
            "billing.invoice_issued",
            "Invoice",
            invoice.Id.Value.ToString(),
            afterJson: System.Text.Json.JsonSerializer.Serialize(new { invoice.Number, invoice.AmountMinor, invoice.Currency, Status = invoice.Status.ToString() }));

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
