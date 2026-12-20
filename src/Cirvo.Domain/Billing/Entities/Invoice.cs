using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Billing.Entities;

public sealed class Invoice : TenantEntity<InvoiceId>
{
    private Invoice()
    {
    }

    public Subscription? Subscription { get; private set; }

    public SubscriptionId SubscriptionId { get; private set; }

    public string Number { get; private set; } = string.Empty;

    public DateOnly PeriodStart { get; private set; }

    public DateOnly PeriodEnd { get; private set; }

    public long AmountMinor { get; private set; }

    public string Currency { get; private set; } = "USD";

    public InvoiceStatus Status { get; private set; }

    public string? PdfObjectKey { get; private set; }

    public string? ProviderInvoiceId { get; private set; }

    public DateTimeOffset IssuedAt { get; private set; }

    public DateTimeOffset? PaidAt { get; private set; }

    public static Invoice Issue(SubscriptionId subscriptionId, string number, DateOnly start, DateOnly end, long amountMinor, string currency, InvoiceStatus status, DateTimeOffset now) => new()
    {
        Id = InvoiceId.New(),
        SubscriptionId = subscriptionId,
        Number = Guard.AgainstNullOrWhiteSpace(number),
        PeriodStart = start,
        PeriodEnd = end,
        AmountMinor = amountMinor,
        Currency = currency,
        Status = status,
        IssuedAt = now,
    };

    public void MarkPaid(DateTimeOffset paidAt)
    {
        Status = InvoiceStatus.Paid;
        PaidAt = paidAt;
    }

    public void MarkFailed() => Status = InvoiceStatus.Failed;

    public void MarkVoid() => Status = InvoiceStatus.Void;
}
