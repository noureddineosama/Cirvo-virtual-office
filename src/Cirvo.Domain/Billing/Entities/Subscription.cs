using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Billing.Entities;

public sealed class Subscription : TenantAggregate<SubscriptionId>
{
    private Subscription()
    {
    }

    private readonly List<Invoice> _invoices = [];

    public IReadOnlyCollection<Invoice> Invoices => _invoices;

    public PlanId PlanId { get; private set; }

    public SubscriptionStatus Status { get; private set; }

    public BillingInterval Interval { get; private set; }

    public int Seats { get; private set; }

    public DateTimeOffset? TrialStartedAt { get; private set; }

    public DateTimeOffset? TrialEndsAt { get; private set; }

    public DateTimeOffset? CurrentPeriodStart { get; private set; }

    public DateTimeOffset? CurrentPeriodEnd { get; private set; }

    public DateTimeOffset? GracePeriodEndsAt { get; private set; }

    public DateTimeOffset? CanceledAt { get; private set; }

    public string? ProviderCustomerId { get; private set; }

    public string? ProviderSubscriptionId { get; private set; }

    public static Subscription StartTrial(PlanId planId, int seats, DateTimeOffset now, int trialDays) => new()
    {
        Id = SubscriptionId.New(),
        PlanId = planId,
        Status = SubscriptionStatus.Trial,
        Interval = BillingInterval.Monthly,
        Seats = Guard.AgainstOutOfRange(seats, 1, int.MaxValue),
        TrialStartedAt = now,
        TrialEndsAt = now.AddDays(trialDays),
    };
}
