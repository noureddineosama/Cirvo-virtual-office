namespace Cirvo.Application.Features.Billing;

public sealed record SubscriptionDto(
    Guid Id,
    string PlanCode,
    string PlanName,
    string Status,
    string Interval,
    int Seats,
    bool IsReadOnly,
    DateTimeOffset? TrialStartedAt,
    DateTimeOffset? TrialEndsAt,
    DateTimeOffset? CurrentPeriodStart,
    DateTimeOffset? CurrentPeriodEnd,
    DateTimeOffset? GracePeriodEndsAt,
    DateTimeOffset? CanceledAt);

public sealed record UsageMeterDto(
    string Key,
    decimal Used,
    decimal? Limit,
    decimal UtilizationPercent,
    bool WarningReached,
    bool LimitReached);

public sealed record InvoiceDto(
    Guid Id,
    string Number,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    long AmountMinor,
    string Currency,
    string Status,
    DateTimeOffset IssuedAt,
    DateTimeOffset? PaidAt);

public sealed record BillingOverviewDto(
    SubscriptionDto Subscription,
    IReadOnlyDictionary<string, bool> FeatureFlags,
    IReadOnlyList<UsageMeterDto> Meters,
    IReadOnlyList<InvoiceDto> Invoices);
