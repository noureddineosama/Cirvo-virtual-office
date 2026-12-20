namespace Cirvo.Application.Features.Organization;

public sealed record OrganizationDetailsDto(
    Guid Id,
    string Name,
    string Slug,
    string Status,
    string TimeZoneId,
    string Language,
    string WeekStartsOn,
    DateTimeOffset? TrialEndsAt,
    string GuestApproval,
    bool RecordingsAllowed,
    bool MentorsMayRecord,
    int SessionTimeoutMinutes,
    int RecordingRetentionDays);
