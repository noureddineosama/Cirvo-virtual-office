using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Billing;

internal sealed class TransitionSubscriptionStatusCommandHandler(
    IBillingStore store,
    IAuditTrail auditTrail,
    TimeProvider clock) : ICommandHandler<TransitionSubscriptionStatusCommand, SubscriptionDto>
{
    public async Task<Result<SubscriptionDto>> Handle(TransitionSubscriptionStatusCommand request, CancellationToken cancellationToken)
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

        var org = await store.GetCurrentOrganizationAsync(cancellationToken);
        var now = clock.GetUtcNow();
        var previousStatus = subscription.Status;

        try
        {
            switch (request.TargetStatus)
            {
                case SubscriptionStatus.Active:
                    subscription.Activate(now, request.Interval ?? subscription.Interval);
                    org?.Activate();
                    break;
                case SubscriptionStatus.PastDue:
                    subscription.MarkPastDue(now.AddDays(request.GracePeriodDays ?? 7));
                    break;
                case SubscriptionStatus.Canceled:
                    subscription.Cancel(now);
                    org?.EnterReadOnly();
                    break;
                case SubscriptionStatus.Expired:
                    subscription.Expire();
                    org?.EnterReadOnly();
                    break;
                default:
                    return Error.Conflict(ErrorCodes.Billing.InvalidTransition, "Unsupported subscription status transition.");
            }
        }
        catch (InvalidOperationException ex)
        {
            return Error.Conflict(ErrorCodes.Billing.InvalidTransition, ex.Message);
        }

        auditTrail.Record(
            AuditCategory.Billing,
            "billing.subscription_status_changed",
            "Subscription",
            subscription.Id.Value.ToString(),
            beforeJson: System.Text.Json.JsonSerializer.Serialize(new { Status = previousStatus.ToString() }),
            afterJson: System.Text.Json.JsonSerializer.Serialize(new { Status = subscription.Status.ToString() }),
            reason: request.Reason);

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
