using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Billing;

internal sealed class UpdateSeatsCommandHandler(
    IBillingStore store,
    IAuditTrail auditTrail) : ICommandHandler<UpdateSeatsCommand, SubscriptionDto>
{
    public async Task<Result<SubscriptionDto>> Handle(UpdateSeatsCommand request, CancellationToken cancellationToken)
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

        var activeMembers = await store.CountActiveSeatsAsync(cancellationToken);
        if (request.Seats < activeMembers)
        {
            return Error.Conflict(
                ErrorCodes.Billing.SeatsBelowActiveMembers,
                $"Seat count ({request.Seats}) cannot be lower than active members ({activeMembers}).");
        }

        var maxSeatsFeature = plan.Features.FirstOrDefault(f => f.FeatureKey == PlanFeatureKeys.MaxSeats);
        if (maxSeatsFeature?.LimitValue is { } maxSeats && request.Seats > maxSeats)
        {
            return Error.Forbidden(
                ErrorCodes.Billing.PlanLimitReached,
                $"Plan {plan.Name} allows at most {maxSeats} seats.");
        }

        var before = subscription.Seats;
        subscription.UpdateSeats(request.Seats);

        auditTrail.Record(
            AuditCategory.Billing,
            "billing.seats_updated",
            "Subscription",
            subscription.Id.Value.ToString(),
            beforeJson: System.Text.Json.JsonSerializer.Serialize(new { Seats = before }),
            afterJson: System.Text.Json.JsonSerializer.Serialize(new { request.Seats }));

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
