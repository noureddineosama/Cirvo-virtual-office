using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Billing;

internal sealed class GetBillingOverviewQueryHandler(
    IBillingStore store,
    IEntitlementService entitlements) : IQueryHandler<GetBillingOverviewQuery, BillingOverviewDto>
{
    public async Task<Result<BillingOverviewDto>> Handle(GetBillingOverviewQuery request, CancellationToken cancellationToken)
    {
        var snapshot = await entitlements.GetSnapshotAsync(cancellationToken);
        var subscription = await store.GetCurrentSubscriptionAsync(cancellationToken);
        if (subscription is null)
        {
            return Error.NotFound(ErrorCodes.Billing.SubscriptionNotFound, "No subscription found for this organization.");
        }

        var invoices = await store.ListInvoicesAsync(cancellationToken);

        return new BillingOverviewDto(
            new SubscriptionDto(
                subscription.Id.Value,
                snapshot.PlanCode,
                snapshot.PlanName,
                subscription.Status.ToString(),
                subscription.Interval.ToString(),
                subscription.Seats,
                snapshot.IsReadOnly,
                subscription.TrialStartedAt,
                subscription.TrialEndsAt,
                subscription.CurrentPeriodStart,
                subscription.CurrentPeriodEnd,
                subscription.GracePeriodEndsAt,
                subscription.CanceledAt),
            snapshot.FeatureFlags,
            snapshot.Meters.Select(m => new UsageMeterDto(
                m.Key.ToString(),
                m.Used,
                m.Limit,
                m.UtilizationPercent,
                m.WarningReached,
                m.LimitReached)).ToList(),
            invoices.OrderByDescending(i => i.IssuedAt)
                .Select(i => new InvoiceDto(
                    i.Id.Value,
                    i.Number,
                    i.PeriodStart,
                    i.PeriodEnd,
                    i.AmountMinor,
                    i.Currency,
                    i.Status.ToString(),
                    i.IssuedAt,
                    i.PaidAt))
                .ToList());
    }
}
