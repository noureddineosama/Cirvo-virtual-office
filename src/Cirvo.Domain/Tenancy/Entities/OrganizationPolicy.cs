using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Tenancy.Entities;

/// <summary>Organization preferences screen (one row per organization).</summary>
public sealed class OrganizationPolicy : TenantEntity<OrganizationPolicyId>
{
    private OrganizationPolicy()
    {
    }

    public GuestApprovalMode GuestApproval { get; private set; } = GuestApprovalMode.Required;

    public RoleId? DefaultGuestRoleId { get; private set; }

    public bool RecordingsAllowed { get; private set; }

    public bool MentorsMayRecord { get; private set; }

    public string? RecordingConsentNotice { get; private set; }

    public bool DailySummaryEmailEnabled { get; private set; }

    public int SessionTimeoutMinutes { get; private set; } = 30;

    public int RecordingRetentionDays { get; private set; } = 90;

    public static OrganizationPolicy Defaults() => new() { Id = OrganizationPolicyId.New() };
}
