namespace Cirvo.Application.Features.Billing;

public sealed record PlanFeatureDto(
    string FeatureKey,
    long? LimitValue,
    bool? Enabled,
    string? TextValue);

public sealed record PlanDto(
    Guid Id,
    string Code,
    string Name,
    long PricePerSeatMinor,
    string Currency,
    int YearlyFreeMonths,
    int TrialDays,
    IReadOnlyList<PlanFeatureDto> Features);
