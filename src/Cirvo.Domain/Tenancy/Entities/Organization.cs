using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Tenancy.Entities;

/// <summary>A tenant: a company or school. Global aggregate that owns the tenant-scoped data hanging off its id.</summary>
public sealed class Organization : GlobalAggregate<OrganizationId>
{
    private Organization()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public OrganizationStatus Status { get; private set; }

    public string TimeZoneId { get; private set; } = "UTC";

    public string Language { get; private set; } = "en";

    public DayOfWeek WeekStartsOn { get; private set; } = DayOfWeek.Saturday;

    public string? CountryCode { get; private set; }

    public string? StudentCountBand { get; private set; }

    public DateTimeOffset? ApprovedAt { get; private set; }

    public UserId? ApprovedBy { get; private set; }

    public DateTimeOffset? TrialEndsAt { get; private set; }

    public DateTimeOffset? SuspendedAt { get; private set; }

    public string? SuspensionReason { get; private set; }

    public string SettingsJson { get; private set; } = "{}";

    /// <summary>Creates a new organization in the given initial status (for example pending approval).</summary>
    public static Organization Provision(string name, string slug, string timeZoneId, string language, OrganizationStatus status) =>
        new()
        {
            Id = OrganizationId.New(),
            Name = Guard.AgainstNullOrWhiteSpace(name, nameof(name)),
            Slug = Guard.AgainstNullOrWhiteSpace(slug, nameof(slug)),
            TimeZoneId = Guard.AgainstNullOrWhiteSpace(timeZoneId, nameof(timeZoneId)),
            Language = Guard.AgainstNullOrWhiteSpace(language, nameof(language)),
            Status = status,
        };
}
