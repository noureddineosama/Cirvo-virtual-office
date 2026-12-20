namespace Cirvo.Application.Features.Recordings;

public sealed record RecordingDto(
    Guid Id,
    Guid? ScheduledSessionId,
    Guid? RoomId,
    Guid? TeamId,
    Guid StartedByMemberId,
    string Status,
    string? FileName,
    DateTimeOffset StartedAt,
    DateTimeOffset? EndedAt,
    int? DurationSeconds,
    long? SizeBytes,
    int UploadProgressPercent,
    int AttemptCount,
    int MaxAttempts,
    DateTimeOffset? NextRetryAt,
    string? FailureCode,
    string? FailureMessage,
    DateTimeOffset? UploadedAt,
    int ConsentCount);

public sealed record RecordingAccessLinkDto(
    Guid RecordingId,
    string AccessUrl,
    string FileName,
    DateTimeOffset AccessedAt);

public sealed record DriveConnectionDto(
    string Status,
    string? AccountEmail,
    string? FolderPath,
    string? Scopes,
    DateTimeOffset? ConnectedAt,
    DateTimeOffset? LastCheckedAt,
    string? ErrorCode);

public sealed record DriveOAuthStartDto(
    string AuthorizationUrl,
    string State,
    DateTimeOffset ExpiresAt);
