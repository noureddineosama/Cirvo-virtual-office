using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Workspaces.Entities;

/// <summary>Guest minutes consumed per organization per month (billing meter source).</summary>
public sealed class GuestMinuteUsage : TenantEntity<GuestMinuteUsageId>
{
    private GuestMinuteUsage()
    {
    }

    /// <summary>First day of the month.</summary>
    public DateOnly PeriodMonth { get; private set; }

    public long Minutes { get; private set; }

    public static GuestMinuteUsage Open(DateOnly periodMonth) => new() { Id = GuestMinuteUsageId.New(), PeriodMonth = periodMonth };

    public void AddMinutes(long minutes) => Minutes += Guard.AgainstOutOfRange(minutes, 1, 100_000);
}
