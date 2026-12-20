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

    public decimal UtilizationPercent =>
        LimitValue is > 0 ? Math.Round(Used / LimitValue.Value * 100m, 2, MidpointRounding.AwayFromZero) : 0m;

    public bool IsWarningThresholdReached => LimitValue is > 0 && UtilizationPercent >= 80m;

    public bool IsLimitReached => LimitValue is > 0 && Used >= LimitValue.Value;

    public bool WouldExceedLimit(decimal additional) =>
        LimitValue is > 0 && Used + additional > LimitValue.Value;

    public void SetUsage(decimal used, DateTimeOffset now)
    {
        Used = Math.Max(0m, used);
        UpdatedAtUtc = now;
    }

    public void Increment(decimal delta, DateTimeOffset now)
    {
        if (delta < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(delta), "Delta must be non-negative.");
        }

        Used += delta;
        UpdatedAtUtc = now;
    }

    public void UpdateLimit(decimal? limit, DateTimeOffset now)
    {
        LimitValue = limit;
        UpdatedAtUtc = now;
    }
}
