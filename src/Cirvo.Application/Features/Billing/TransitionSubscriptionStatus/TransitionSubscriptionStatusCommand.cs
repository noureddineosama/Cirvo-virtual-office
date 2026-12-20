using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;

namespace Cirvo.Application.Features.Billing;

public sealed record TransitionSubscriptionStatusCommand(
    SubscriptionStatus TargetStatus,
    BillingInterval? Interval = null,
    int? GracePeriodDays = null,
    string? Reason = null) : ICommand<SubscriptionDto>, IRequirePermission
{
    public string Permission => Permissions.BillingManage;
}
