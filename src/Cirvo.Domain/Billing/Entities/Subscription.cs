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

    public bool IsWritable => Status is SubscriptionStatus.Trial or SubscriptionStatus.Active or SubscriptionStatus.PastDue;

    public bool IsReadOnly => Status is SubscriptionStatus.Expired or SubscriptionStatus.Canceled;

    public bool IsTrialExpired(DateTimeOffset now) =>
        Status == SubscriptionStatus.Trial && TrialEndsAt is { } end && now >= end;

    public void Activate(DateTimeOffset now, BillingInterval interval, int? seats = null)
    {
        Status = SubscriptionStatus.Active;
        Interval = interval;
        if (seats is { } s)
        {
            Seats = Guard.AgainstOutOfRange(s, 1, int.MaxValue);
        }

        CurrentPeriodStart = now;
        CurrentPeriodEnd = interval == BillingInterval.Yearly ? now.AddYears(1) : now.AddMonths(1);
        GracePeriodEndsAt = null;
        CanceledAt = null;
    }

    public void MarkPastDue(DateTimeOffset gracePeriodEndsAt)
    {
        if (Status != SubscriptionStatus.Active)
        {
            throw new InvalidOperationException($"Cannot transition subscription from {Status} to {SubscriptionStatus.PastDue}.");
        }

        Status = SubscriptionStatus.PastDue;
        GracePeriodEndsAt = gracePeriodEndsAt;
    }

    public void Cancel(DateTimeOffset now)
    {
        if (Status is not (SubscriptionStatus.Active or SubscriptionStatus.PastDue or SubscriptionStatus.Trial))
        {
            throw new InvalidOperationException($"Cannot cancel subscription in status {Status}.");
        }

        Status = SubscriptionStatus.Canceled;
        CanceledAt = now;
    }

    public void Expire()
    {
        if (Status is not (SubscriptionStatus.Trial or SubscriptionStatus.PastDue))
        {
            throw new InvalidOperationException($"Cannot expire subscription in status {Status}.");
        }

        Status = SubscriptionStatus.Expired;
    }

    public void ChangePlan(PlanId newPlanId, BillingInterval? interval = null)
    {
        PlanId = newPlanId;
        if (interval is { } i)
        {
            Interval = i;
        }
    }

    public void UpdateSeats(int seats)
    {
        Seats = Guard.AgainstOutOfRange(seats, 1, int.MaxValue);
    }
}
