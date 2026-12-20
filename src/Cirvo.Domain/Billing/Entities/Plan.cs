using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Billing.Entities;

/// <summary>Catalogue plan (Starter $0, Academy $8, Institution $14 per seat). Money is stored in minor units.</summary>
public sealed class Plan : GlobalAggregate<PlanId>
{
    private Plan()
    {
    }

    private readonly List<PlanFeature> _features = [];

    public IReadOnlyCollection<PlanFeature> Features => _features;

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public long PricePerSeatMinor { get; private set; }

    public string Currency { get; private set; } = "USD";

    public int YearlyFreeMonths { get; private set; } = 2;

    public int TrialDays { get; private set; } = 14;

    public bool IsPublic { get; private set; } = true;

    public static Plan Define(string code, string name, long pricePerSeatMinor, string currency) => new()
    {
        Id = PlanId.New(),
        Code = Guard.AgainstNullOrWhiteSpace(code),
        Name = Guard.AgainstNullOrWhiteSpace(name),
        PricePerSeatMinor = pricePerSeatMinor,
        Currency = Guard.AgainstNullOrWhiteSpace(currency),
    };

    public PlanFeature AddLimit(string key, long? limit)
    {
        var feature = PlanFeature.Limit(Id, key, limit);
        _features.Add(feature);
        return feature;
    }

    public PlanFeature AddFlag(string key, bool enabled)
    {
        var feature = PlanFeature.Flag(Id, key, enabled);
        _features.Add(feature);
        return feature;
    }
}
