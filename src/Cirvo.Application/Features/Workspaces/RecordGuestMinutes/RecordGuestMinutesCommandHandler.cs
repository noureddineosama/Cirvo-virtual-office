using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

internal sealed class RecordGuestMinutesCommandHandler(
    IWorkspaceStore store,
    IEntitlementService entitlements,
    TimeProvider clock) : ICommandHandler<RecordGuestMinutesCommand, GuestMinutesResultDto>
{
    public async Task<Result<GuestMinutesResultDto>> Handle(RecordGuestMinutesCommand request, CancellationToken cancellationToken)
    {
        var quota = await entitlements.CheckQuotaAsync(UsageMeterKey.GuestMinutes, request.Minutes, cancellationToken);
        if (!quota.Allowed)
        {
            return Error.Forbidden(quota.ErrorCode ?? ErrorCodes.Billing.PlanLimitReached, quota.Message ?? "Guest minutes limit reached.");
        }

        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var periodMonth = new DateOnly(today.Year, today.Month, 1);
        var total = await store.AddGuestMinutesAsync(periodMonth, request.Minutes, cancellationToken);
        await entitlements.RecordUsageAsync(UsageMeterKey.GuestMinutes, request.Minutes, cancellationToken);
        return new GuestMinutesResultDto(periodMonth, total);
    }
}
