using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Billing.Entities;

/// <summary>Provider tokens only (never card numbers).</summary>
public sealed class PaymentMethod : TenantEntity<PaymentMethodId>
{
    private PaymentMethod()
    {
    }

    public string Provider { get; private set; } = string.Empty;

    public string ProviderPaymentMethodId { get; private set; } = string.Empty;

    public string? Brand { get; private set; }

    public string? Last4 { get; private set; }

    public int? ExpMonth { get; private set; }

    public int? ExpYear { get; private set; }

    public bool IsDefault { get; private set; }

    public static PaymentMethod Attach(string provider, string providerPaymentMethodId, bool isDefault) => new()
    {
        Id = PaymentMethodId.New(),
        Provider = Guard.AgainstNullOrWhiteSpace(provider),
        ProviderPaymentMethodId = Guard.AgainstNullOrWhiteSpace(providerPaymentMethodId),
        IsDefault = isDefault,
    };
}
