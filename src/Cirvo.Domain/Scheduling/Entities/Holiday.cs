using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Scheduling.Entities;

public sealed class Holiday : TenantEntity<HolidayId>
{
    private Holiday()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public DateOnly Date { get; private set; }

    /// <summary>Null = the whole organization.</summary>
    public TeamId? TeamId { get; private set; }

    public static Holiday Declare(string name, DateOnly date, TeamId? teamId) => new()
    {
        Id = HolidayId.New(),
        Name = Guard.AgainstNullOrWhiteSpace(name),
        Date = date,
        TeamId = teamId,
    };
}
