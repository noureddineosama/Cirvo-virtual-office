using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Billing;

public sealed record UpdateSeatsCommand(int Seats) : ICommand<SubscriptionDto>, IRequirePermission
{
    public string Permission => Permissions.BillingManage;
}
