using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Billing;

internal sealed class ListPlansQueryHandler(IBillingStore store)
    : IQueryHandler<ListPlansQuery, IReadOnlyList<PlanDto>>
{
    public async Task<Result<IReadOnlyList<PlanDto>>> Handle(ListPlansQuery request, CancellationToken cancellationToken)
    {
        var plans = await store.ListPlansAsync(cancellationToken);
        var result = plans
            .Where(p => p.IsPublic)
            .OrderBy(p => p.PricePerSeatMinor)
            .Select(p => new PlanDto(
                p.Id.Value,
                p.Code,
                p.Name,
                p.PricePerSeatMinor,
                p.Currency,
                p.YearlyFreeMonths,
                p.TrialDays,
                p.Features
                    .OrderBy(f => f.FeatureKey, StringComparer.Ordinal)
                    .Select(f => new PlanFeatureDto(f.FeatureKey, f.LimitValue, f.Enabled, f.TextValue))
                    .ToList()))
            .ToList();

        return result;
    }
}
