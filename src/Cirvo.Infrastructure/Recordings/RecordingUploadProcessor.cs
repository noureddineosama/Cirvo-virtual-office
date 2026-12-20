using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Hangfire;
using Microsoft.Extensions.Logging;

namespace Cirvo.Infrastructure.Recordings;

/// <summary>
/// ADR-005 resumable upload state machine:
/// <c>Queued -> Uploading -> Uploaded</c>, <c>Uploading -> Retrying (n &lt;= 5) -> Failed</c>.
/// Guarantees zero duplicates via Drive <c>appProperties</c> lookup, persists resumable upload session URI,
/// handles 401 (revoked grant -> DriveConnection.Expired + admin alert), 403 (quota full), 429/5xx/network drop
/// (exponential backoff with jitter), and deletes temporary object storage on success.
/// </summary>
public sealed class RecordingUploadProcessor(
    IRecordingStore store,
    ITempRecordingStorage tempStorage,
    IGoogleOAuthService oauthService,
    IGoogleDriveClient driveClient,
    IDriveTokenProtector protector,
    INotificationService notifications,
    IBackgroundJobs backgroundJobs,
    TimeProvider clock,
    ILogger<RecordingUploadProcessor> logger) : IRecordingUploadProcessor
{
    [Queue("recordings")]
    public async Task ProcessAsync(RecordingId recordingId, CancellationToken cancellationToken = default)
    {
        var recording = await store.FindRecordingByIdAsync(recordingId, cancellationToken);
        if (recording is null)
        {
            return;
        }

        // Idempotent guard: already uploaded or deleted -> no-op.
        if (recording.Status is RecordingStatus.Uploaded or RecordingStatus.Deleted)
        {
            return;
        }

        if (recording.Status is not (RecordingStatus.Queued or RecordingStatus.Retrying))
        {
            return;
        }

        var now = clock.GetUtcNow();
        var attempt = recording.BeginUpload(now);
        store.AddUploadAttempt(attempt);
        await store.SaveChangesAsync(cancellationToken);

        var drive = await store.GetDriveConnectionAsync(cancellationToken);
        if (drive is null || !drive.IsUsable)
        {
            attempt.CompleteFailed(null, ErrorCodes.Recording.DriveDisconnected, clock.GetUtcNow());
            recording.MarkFailed(ErrorCodes.Recording.DriveDisconnected, "Google Drive is not connected.");
            await store.SaveChangesAsync(cancellationToken);
            await NotifyAdminsUploadFailedAsync(recording.FileName ?? recording.Id.Value.ToString(), "Google Drive is not connected.", cancellationToken);
            return;
        }

        try
        {
            var refreshToken = protector.Unprotect(drive.RefreshTokenEncrypted!);
            var accessToken = await oauthService.RefreshAccessTokenAsync(refreshToken, cancellationToken);

            // Step 1: Idempotency check via Drive appProperties -> zero duplicate files even on duplicate job triggers.
            var existing = await driveClient.FindFileByRecordingIdAsync(accessToken, recording.Id.Value, cancellationToken);
            if (existing is not null)
            {
                await CompleteUploadedAsync(recording, attempt, drive, existing, cancellationToken);
                return;
            }

            if (string.IsNullOrWhiteSpace(recording.TempObjectKey) || !await tempStorage.ExistsAsync(recording.TempObjectKey, cancellationToken))
            {
                attempt.CompleteFailed(null, ErrorCodes.Recording.NotFound, clock.GetUtcNow());
                recording.MarkFailed(ErrorCodes.Recording.NotFound, "Temporary recording file is missing.");
                await store.SaveChangesAsync(cancellationToken);
                return;
            }

            // Step 2: Reuse persisted resumable upload session URI if present; otherwise create folder hierarchy & initiate session.
            var sessionUri = recording.UploadSessionUri;
            if (string.IsNullOrWhiteSpace(sessionUri))
            {
                var org = await store.GetCurrentOrganizationAsync(cancellationToken);
                var folderId = await driveClient.EnsureFolderPathAsync(
                    accessToken,
                    org?.Name ?? "Cirvo",
                    recording.StartedAt.Year,
                    recording.StartedAt.Month,
                    cancellationToken);

                drive.UpdateFolder(folderId, $"{org?.Name ?? "Cirvo"} / {recording.StartedAt:yyyy} / {recording.StartedAt:MM}");

                sessionUri = await driveClient.InitiateResumableUploadAsync(
                    accessToken,
                    folderId,
                    recording.FileName ?? $"{recording.Id.Value:N}.mp4",
                    "video/mp4",
                    recording.Id.Value,
                    cancellationToken);

                recording.PersistUploadSessionUri(sessionUri);
                recording.UpdateProgress(10);
                await store.SaveChangesAsync(cancellationToken);
            }

            // Step 3: Upload content to the resumable session URI.
            var totalLength = await tempStorage.GetLengthAsync(recording.TempObjectKey, cancellationToken);
            await using var stream = await tempStorage.OpenReadAsync(recording.TempObjectKey, cancellationToken);
            var uploaded = await driveClient.UploadResumableContentAsync(sessionUri, stream, totalLength, cancellationToken);

            await CompleteUploadedAsync(recording, attempt, drive, uploaded, cancellationToken);
        }
        catch (DriveApiException ex) when (ex.IsAuthRevoked)
        {
            var finishedAt = clock.GetUtcNow();
            drive.MarkExpired(ErrorCodes.Recording.DriveExpired, finishedAt);
            attempt.CompleteFailed((int?)ex.StatusCode ?? 401, ErrorCodes.Recording.DriveExpired, finishedAt);
            recording.MarkFailed(ErrorCodes.Recording.DriveExpired, "Google Drive authorization was revoked or expired. Please reconnect Google Drive.");
            await store.SaveChangesAsync(cancellationToken);
            await NotifyAdminsUploadFailedAsync(
                recording.FileName ?? recording.Id.Value.ToString(),
                "Google Drive authorization expired or was revoked. Reconnect Drive and retry the upload.",
                cancellationToken);
        }
        catch (DriveApiException ex) when (ex.IsQuotaExceeded)
        {
            var finishedAt = clock.GetUtcNow();
            attempt.CompleteFailed((int?)ex.StatusCode ?? 403, ErrorCodes.Recording.DriveStorageFull, finishedAt);
            recording.MarkFailed(ErrorCodes.Recording.DriveStorageFull, "Drive storage is full. Free up space, then retry.");
            await store.SaveChangesAsync(cancellationToken);
            await NotifyAdminsUploadFailedAsync(
                recording.FileName ?? recording.Id.Value.ToString(),
                "Google Drive storage is full. Free up space, then retry.",
                cancellationToken);
        }
        catch (DriveApiException ex) when (ex.IsRetryable)
        {
            var finishedAt = clock.GetUtcNow();
            var errorCode = ex.IsRateLimited ? "drive.rate_limited" : "drive.transient_error";
            var backoff = ComputeBackoffWithJitter(recording.AttemptCount);
            var nextRetryAt = finishedAt.Add(backoff);

            recording.ScheduleRetry(nextRetryAt, errorCode, ex.Message);
            if (recording.Status == RecordingStatus.Failed)
            {
                attempt.CompleteFailed((int?)ex.StatusCode, errorCode, finishedAt);
                await store.SaveChangesAsync(cancellationToken);
                await NotifyAdminsUploadFailedAsync(recording.FileName ?? recording.Id.Value.ToString(), ex.Message, cancellationToken);
            }
            else
            {
                attempt.CompleteRetryable((int?)ex.StatusCode, errorCode, finishedAt);
                await store.SaveChangesAsync(cancellationToken);
                backgroundJobs.Schedule<IRecordingUploadProcessor>(
                    p => p.ProcessAsync(recording.Id, CancellationToken.None),
                    backoff);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Unexpected failure uploading recording {RecordingId}", recording.Id.Value);
            var finishedAt = clock.GetUtcNow();
            attempt.CompleteFailed(null, ErrorCodes.Server.Error, finishedAt);
            recording.MarkFailed(ErrorCodes.Server.Error, ex.Message);
            await store.SaveChangesAsync(cancellationToken);
            await NotifyAdminsUploadFailedAsync(recording.FileName ?? recording.Id.Value.ToString(), ex.Message, cancellationToken);
        }
    }

    private async Task CompleteUploadedAsync(
        Domain.Recordings.Entities.Recording recording,
        Domain.Recordings.Entities.UploadAttempt attempt,
        Domain.Recordings.Entities.DriveConnection drive,
        DriveFileInfo fileInfo,
        CancellationToken cancellationToken)
    {
        var finishedAt = clock.GetUtcNow();
        var tempKey = recording.TempObjectKey;

        attempt.CompleteSucceeded(200, finishedAt);
        recording.MarkUploaded(fileInfo.FileId, fileInfo.WebViewLink, finishedAt);
        recording.ClearTempObjectKey();
        drive.TouchChecked(finishedAt);
        await store.SaveChangesAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(tempKey))
        {
            await tempStorage.DeleteAsync(tempKey, cancellationToken);
        }
    }

    private async Task NotifyAdminsUploadFailedAsync(string fileName, string reason, CancellationToken cancellationToken)
    {
        var adminUserIds = await store.ListOrgAdminUserIdsAsync(cancellationToken);
        if (adminUserIds.Count == 0)
        {
            return;
        }

        await notifications.DispatchManyAsync(
            adminUserIds,
            NotificationType.UploadFailed,
            "recording.upload_failed",
            new Dictionary<string, string>
            {
                ["fileName"] = fileName,
                ["reason"] = reason,
            },
            cancellationToken: cancellationToken);
    }

    internal static TimeSpan ComputeBackoffWithJitter(int attemptNumber)
    {
        var baseSeconds = Math.Min(3600, Math.Pow(2, Math.Clamp(attemptNumber, 1, 10)) * 15);
        var jitter = Random.Shared.NextDouble() * 0.25 * baseSeconds;
        return TimeSpan.FromSeconds(baseSeconds + jitter);
    }
}
