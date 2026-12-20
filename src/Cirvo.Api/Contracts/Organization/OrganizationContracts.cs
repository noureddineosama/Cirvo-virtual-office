using Cirvo.Domain.Enums;

namespace Cirvo.Api.Contracts.Organization;

public sealed record UpdateOrganizationRequest(
    string? Name = null,
    string? TimeZoneId = null,
    string? Language = null,
    DayOfWeek? WeekStartsOn = null,
    GuestApprovalMode? GuestApproval = null,
    bool? RecordingsAllowed = null,
    bool? MentorsMayRecord = null,
    int? SessionTimeoutMinutes = null,
    int? RecordingRetentionDays = null);
