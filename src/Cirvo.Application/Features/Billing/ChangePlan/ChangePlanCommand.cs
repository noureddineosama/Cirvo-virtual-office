using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;

namespace Cirvo.Application.Features.Billing;

public sealed record ChangePlanCommand(
    string PlanCode,
    BillingInterval? Interval = null) : ICommand<SubscriptionDto>, IRequirePermission
{
    public string Permission => Permissions.BillingManage;
}
