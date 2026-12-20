using Cirvo.Domain.Billing.Entities;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>
/// Payment/invoicing provider boundary. The pilot ships with manual invoicing; a payment gateway (Stripe)
/// plugs into this interface post-pilot without touching Application handlers.
/// </summary>
public interface IBillingProvider
{
    string ProviderName { get; }

    Task<string> CreateManualInvoiceNumberAsync(DateTimeOffset now, CancellationToken cancellationToken = default);
}
