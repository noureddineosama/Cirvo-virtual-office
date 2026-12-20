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

    public bool CanManualRetry => Status == RecordingStatus.Failed;

    public bool IsRetentionExpired(DateTimeOffset now, int retentionDays) =>
        Status != RecordingStatus.Deleted
        && UploadedAt is { } uploadedAt
        && now >= uploadedAt.AddDays(retentionDays);

    public void AttachEgress(string egressId, string fileName)
    {
        EgressId = Guard.AgainstNullOrWhiteSpace(egressId, nameof(egressId));
        FileName = Guard.AgainstNullOrWhiteSpace(fileName, nameof(fileName));
    }

    public void MarkFinalizing(DateTimeOffset endedAt)
    {
        if (Status != RecordingStatus.Recording)
        {
            throw new InvalidOperationException($"Cannot finalize recording in status {Status}.");
        }

        Status = RecordingStatus.Finalizing;
        EndedAt = endedAt;
        DurationSeconds = Math.Max(0, (int)Math.Round((endedAt - StartedAt).TotalSeconds));
    }

    public void QueueForUpload(string tempObjectKey, string fileName, long sizeBytes, DateTimeOffset? endedAt = null)
    {
        if (Status is not (RecordingStatus.Recording or RecordingStatus.Finalizing or RecordingStatus.Failed))
        {
            throw new InvalidOperationException($"Cannot queue recording for upload from status {Status}.");
        }

        TempObjectKey = Guard.AgainstNullOrWhiteSpace(tempObjectKey, nameof(tempObjectKey));
        FileName = Guard.AgainstNullOrWhiteSpace(fileName, nameof(fileName));
        SizeBytes = Math.Max(0, sizeBytes);
        if (endedAt is { } end && EndedAt is null)
        {
            EndedAt = end;
            DurationSeconds = Math.Max(0, (int)Math.Round((end - StartedAt).TotalSeconds));
        }

        Status = RecordingStatus.Queued;
        NextRetryAt = null;
        FailureCode = null;
        FailureMessage = null;
    }

    public UploadAttempt BeginUpload(DateTimeOffset now)
    {
        if (Status is not (RecordingStatus.Queued or RecordingStatus.Retrying))
        {
            throw new InvalidOperationException($"Cannot begin upload from status {Status}.");
        }

        AttemptCount++;
        Status = RecordingStatus.Uploading;
        NextRetryAt = null;
        var attempt = UploadAttempt.Begin(Id, AttemptCount, now);
        _uploadAttempts.Add(attempt);
        return attempt;
    }

    public void PersistUploadSessionUri(string sessionUri)
    {
        UploadSessionUri = Guard.AgainstNullOrWhiteSpace(sessionUri, nameof(sessionUri));
    }

    public void UpdateProgress(int percent)
    {
        UploadProgressPercent = Math.Clamp(percent, 0, 100);
    }

    public void MarkUploaded(string driveFileId, string? driveWebLink, DateTimeOffset uploadedAt)
    {
        Status = RecordingStatus.Uploaded;
        DriveFileId = Guard.AgainstNullOrWhiteSpace(driveFileId, nameof(driveFileId));
        DriveWebLink = driveWebLink;
        UploadProgressPercent = 100;
        UploadedAt = uploadedAt;
        UploadSessionUri = null;
        NextRetryAt = null;
        FailureCode = null;
        FailureMessage = null;
    }

    public void ScheduleRetry(DateTimeOffset nextRetryAt, string errorCode, string errorMessage)
    {
        FailureCode = errorCode;
        FailureMessage = errorMessage;

        if (AttemptCount >= MaxAttempts)
        {
            Status = RecordingStatus.Failed;
            NextRetryAt = null;
            return;
        }

        Status = RecordingStatus.Retrying;
        NextRetryAt = nextRetryAt;
    }

    public void MarkFailed(string errorCode, string errorMessage)
    {
        Status = RecordingStatus.Failed;
        FailureCode = errorCode;
        FailureMessage = errorMessage;
        NextRetryAt = null;
    }

    public void RequestManualRetry()
    {
        if (Status != RecordingStatus.Failed)
        {
            throw new InvalidOperationException($"Manual retry is only allowed when status is {RecordingStatus.Failed}.");
        }

        AttemptCount = 0;
        Status = RecordingStatus.Queued;
        NextRetryAt = null;
        FailureCode = null;
        FailureMessage = null;
    }

    public void ClearTempObjectKey() => TempObjectKey = null;

    public void MarkDeleted(DateTimeOffset deletedAt)
    {
        Status = RecordingStatus.Deleted;
        DeletedAt = deletedAt;
        TempObjectKey = null;
        UploadSessionUri = null;
    }

    public RecordingConsent RecordConsent(MemberId? memberId, GuestIdentityId? guestId, string noticeVersion, string? ip, DateTimeOffset now)
    {
        var consent = RecordingConsent.Give(Id, memberId, guestId, noticeVersion, ip, now);
        _consents.Add(consent);
        return consent;
    }

    public RecordingAccessLog RecordAccess(MemberId memberId, RecordingAccessAction action, string? ip, DateTimeOffset now)
    {
        var log = RecordingAccessLog.Log(Id, memberId, action, ip, now);
        _accessLogs.Add(log);
        return log;
    }
}
