using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Billing.Entities;

/// <summary>Seats, spaces, recording GB, guest minutes per period (the usage bars in Billing).</summary>
public sealed class UsageMeter : TenantEntity<UsageMeterId>
{
    private UsageMeter()
    {
    }

    public UsageMeterKey Key { get; private set; }

    public DateOnly PeriodStart { get; private set; }

    public decimal Used { get; private set; }

    public decimal? LimitValue { get; private set; }

    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public static UsageMeter Open(UsageMeterKey key, DateOnly periodStart, decimal? limit) => new()
    {
        Id = UsageMeterId.New(),
        Key = key,
        PeriodStart = periodStart,
        LimitValue = limit,
    };
}
