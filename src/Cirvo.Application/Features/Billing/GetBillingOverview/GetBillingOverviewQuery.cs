using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Billing;

public sealed record GetBillingOverviewQuery : IQuery<BillingOverviewDto>, IRequirePermission
{
    public string Permission => Permissions.BillingView;
}
