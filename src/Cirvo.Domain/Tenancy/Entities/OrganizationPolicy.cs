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

    public void Update(
        GuestApprovalMode? guestApproval = null,
        bool? recordingsAllowed = null,
        bool? mentorsMayRecord = null,
        string? recordingConsentNotice = null,
        bool? dailySummaryEmailEnabled = null,
        int? sessionTimeoutMinutes = null,
        int? recordingRetentionDays = null)
    {
        if (guestApproval is { } ga)
        {
            GuestApproval = ga;
        }

        if (recordingsAllowed is { } ra)
        {
            RecordingsAllowed = ra;
        }

        if (mentorsMayRecord is { } mmr)
        {
            MentorsMayRecord = mmr;
        }

        if (recordingConsentNotice is not null)
        {
            RecordingConsentNotice = recordingConsentNotice;
        }

        if (dailySummaryEmailEnabled is { } dse)
        {
            DailySummaryEmailEnabled = dse;
        }

        if (sessionTimeoutMinutes is { } stm && stm > 0)
        {
            SessionTimeoutMinutes = stm;
        }

        if (recordingRetentionDays is { } rrd && rrd > 0)
        {
            RecordingRetentionDays = rrd;
        }
    }
}
