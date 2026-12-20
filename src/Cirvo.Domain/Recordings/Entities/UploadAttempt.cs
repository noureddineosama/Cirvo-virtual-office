using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Recordings.Entities;

public sealed class UploadAttempt : TenantRecord<UploadAttemptId>
{
    private UploadAttempt()
    {
    }

    public Recording? Recording { get; private set; }

    public RecordingId RecordingId { get; private set; }

    public int AttemptNumber { get; private set; }

    public UploadOutcome Outcome { get; private set; }

    public int? HttpStatus { get; private set; }

    public string? ErrorCode { get; private set; }

    public DateTimeOffset StartedAt { get; private set; }

    public DateTimeOffset? FinishedAt { get; private set; }

    public static UploadAttempt Begin(RecordingId recordingId, int attemptNumber, DateTimeOffset now) => new()
    {
        Id = UploadAttemptId.New(),
        RecordingId = recordingId,
        AttemptNumber = Guard.AgainstOutOfRange(attemptNumber, 1, int.MaxValue),
        Outcome = UploadOutcome.InProgress,
        StartedAt = now,
    };
}
