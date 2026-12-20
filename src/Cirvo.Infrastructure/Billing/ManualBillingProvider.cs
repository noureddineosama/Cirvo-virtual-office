using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Infrastructure.Billing;

/// <summary>Pilot manual invoicing provider (Stripe/gateway adapter plugs into IBillingProvider post-pilot).</summary>
public sealed class ManualBillingProvider : IBillingProvider
{
    public string ProviderName => "Manual";

    public Task<string> CreateManualInvoiceNumberAsync(DateTimeOffset now, CancellationToken cancellationToken = default)
    {
        var suffix = Guid.CreateVersion7().ToString("N")[..6].ToUpperInvariant();
        return Task.FromResult($"INV-{now:yyyyMM}-{suffix}");
    }
}
