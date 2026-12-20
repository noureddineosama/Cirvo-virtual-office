using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Recordings.Entities;

public sealed class Recording : TenantAggregate<RecordingId>
{
    private Recording()
    {
    }

    private readonly List<UploadAttempt> _uploadAttempts = [];

    public IReadOnlyCollection<UploadAttempt> UploadAttempts => _uploadAttempts;

    private readonly List<RecordingConsent> _consents = [];

    public IReadOnlyCollection<RecordingConsent> Consents => _consents;

    private readonly List<RecordingAccessLog> _accessLogs = [];

    public IReadOnlyCollection<RecordingAccessLog> AccessLogs => _accessLogs;

    public ScheduledSessionId? ScheduledSessionId { get; private set; }

    public RoomId? RoomId { get; private set; }

    public TeamId? TeamId { get; private set; }

    public MemberId StartedByMemberId { get; private set; }

    public RecordingStatus Status { get; private set; }

    public string? EgressId { get; private set; }

    public string? TempObjectKey { get; private set; }

    public string? FileName { get; private set; }

    public DateTimeOffset StartedAt { get; private set; }

    public DateTimeOffset? EndedAt { get; private set; }

    public int? DurationSeconds { get; private set; }

    public long? SizeBytes { get; private set; }

    /// <summary>Persisted resumable-upload session URI so retries resume instead of restarting (treated as a secret).</summary>
    public string? UploadSessionUri { get; private set; }

    public int UploadProgressPercent { get; private set; }

    public int AttemptCount { get; private set; }

    public int MaxAttempts { get; private set; } = 5;

    public DateTimeOffset? NextRetryAt { get; private set; }

    public string? FailureCode { get; private set; }

    public string? FailureMessage { get; private set; }

    public string? DriveFileId { get; private set; }

    public string? DriveWebLink { get; private set; }

    public DateTimeOffset? UploadedAt { get; private set; }

    public DateTimeOffset? DeletedAt { get; private set; }

    public static Recording Start(ScheduledSessionId? sessionId, RoomId? roomId, TeamId? teamId, MemberId startedBy, DateTimeOffset now) => new()
    {
        Id = RecordingId.New(),
        ScheduledSessionId = sessionId,
        RoomId = roomId,
        TeamId = teamId,
        StartedByMemberId = startedBy,
        Status = RecordingStatus.Recording,
        StartedAt = now,
    };
}
