using Cirvo.Domain.Enums;

namespace Cirvo.Api.Contracts.Billing;

public sealed record ChangePlanRequest(string PlanCode, BillingInterval? Interval = null);

public sealed record UpdateSeatsRequest(int Seats);

public sealed record TransitionSubscriptionStatusRequest(
    SubscriptionStatus TargetStatus,
    BillingInterval? Interval = null,
    int? GracePeriodDays = null,
    string? Reason = null);

public sealed record IssueManualInvoiceRequest(
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    long? OverrideAmountMinor = null);
