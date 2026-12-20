using Cirvo.Domain.Recordings.Entities;

namespace Cirvo.Application.Features.Recordings;

internal static class RecordingMapper
{
    public static RecordingDto ToDto(Recording r) => new(
        r.Id.Value,
        r.ScheduledSessionId?.Value,
        r.RoomId?.Value,
        r.TeamId?.Value,
        r.StartedByMemberId.Value,
        r.Status.ToString(),
        r.FileName,
        r.StartedAt,
        r.EndedAt,
        r.DurationSeconds,
        r.SizeBytes,
        r.UploadProgressPercent,
        r.AttemptCount,
        r.MaxAttempts,
        r.NextRetryAt,
        r.FailureCode,
        r.FailureMessage,
        r.UploadedAt,
        r.Consents.Count);
}
