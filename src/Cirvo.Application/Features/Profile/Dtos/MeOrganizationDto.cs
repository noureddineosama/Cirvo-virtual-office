namespace Cirvo.Application.Features.Profile;

public sealed record MeOrganizationDto(
    Guid Id,
    string Name,
    string Slug,
    string Status,
    string TimeZoneId,
    string Language,
    string WeekStartsOn,
    DateTimeOffset? TrialEndsAt,
    int SessionTimeoutMinutes,
    int GraceMinutes,
    int HeartbeatSeconds,
    int MinAttendancePercent);
