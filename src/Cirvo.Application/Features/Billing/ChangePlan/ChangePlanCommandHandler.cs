using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Billing;

internal sealed class ChangePlanCommandHandler(
    IBillingStore store,
    IAuditTrail auditTrail,
    TimeProvider clock) : ICommandHandler<ChangePlanCommand, SubscriptionDto>
{
    public async Task<Result<SubscriptionDto>> Handle(ChangePlanCommand request, CancellationToken cancellationToken)
    {
        var plan = await store.FindPlanByCodeAsync(request.PlanCode.Trim(), cancellationToken);
        if (plan is null)
        {
            return Error.NotFound(ErrorCodes.Billing.PlanNotFound, "Billing plan not found.");
        }

        var subscription = await store.GetCurrentSubscriptionAsync(cancellationToken);
        if (subscription is null)
        {
            return Error.NotFound(ErrorCodes.Billing.SubscriptionNotFound, "Subscription not found.");
        }

        // Downgrading below current usage never deletes data (ADR-011): over-limit meters block new additions only.
        var previousPlanId = subscription.PlanId;
        subscription.ChangePlan(plan.Id, request.Interval);

        var now = clock.GetUtcNow();
        var periodStart = new DateOnly(now.Year, now.Month, 1);
        var meters = await store.ListMetersForPeriodAsync(periodStart, cancellationToken);
        foreach (var meter in meters)
        {
            var featureKey = meter.Key switch
            {
                UsageMeterKey.Seats => Common.Constants.PlanFeatureKeys.MaxSeats,
                UsageMeterKey.Spaces => Common.Constants.PlanFeatureKeys.MaxSpaces,
                UsageMeterKey.RecordingStorageGb => Common.Constants.PlanFeatureKeys.RecordingStorageGb,
                UsageMeterKey.GuestMinutes => Common.Constants.PlanFeatureKeys.GuestMinutesPerMonth,
                _ => null,
            };

            if (featureKey is not null)
            {
                var feature = plan.Features.FirstOrDefault(f => f.FeatureKey == featureKey);
                meter.UpdateLimit(feature?.LimitValue, now);
            }
        }

        auditTrail.Record(
            AuditCategory.Billing,
            "billing.plan_changed",
            "Subscription",
            subscription.Id.Value.ToString(),
            beforeJson: System.Text.Json.JsonSerializer.Serialize(new { PlanId = previousPlanId.Value }),
            afterJson: System.Text.Json.JsonSerializer.Serialize(new { PlanId = plan.Id.Value, plan.Code, Interval = subscription.Interval.ToString() }));

        await store.SaveChangesAsync(cancellationToken);

        return new SubscriptionDto(
            subscription.Id.Value,
            plan.Code,
            plan.Name,
            subscription.Status.ToString(),
            subscription.Interval.ToString(),
            subscription.Seats,
            subscription.IsReadOnly,
            subscription.TrialStartedAt,
            subscription.TrialEndsAt,
            subscription.CurrentPeriodStart,
            subscription.CurrentPeriodEnd,
            subscription.GracePeriodEndsAt,
            subscription.CanceledAt);
    }
}
