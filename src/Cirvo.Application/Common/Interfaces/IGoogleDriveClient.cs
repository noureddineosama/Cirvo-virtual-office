using Cirvo.Application.Common.Models;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>Google Drive REST v3 resumable upload and idempotency client.</summary>
public interface IGoogleDriveClient
{
    /// <summary>Checks Drive <c>appProperties</c> for <c>cirvo_recording_id</c> so retries never create duplicate files.</summary>
    Task<DriveFileInfo?> FindFileByRecordingIdAsync(string accessToken, Guid recordingId, CancellationToken cancellationToken = default);

    /// <summary>Ensures the <c>Org / Year / Month</c> folder hierarchy exists and returns the leaf folder id.</summary>
    Task<string> EnsureFolderPathAsync(string accessToken, string organizationName, int year, int month, CancellationToken cancellationToken = default);

    /// <summary>Starts a resumable upload session and returns the resumable session URI to persist.</summary>
    Task<string> InitiateResumableUploadAsync(
        string accessToken,
        string folderId,
        string fileName,
        string contentType,
        Guid recordingId,
        CancellationToken cancellationToken = default);

    /// <summary>Uploads or resumes uploading content to an existing resumable session URI.</summary>
    Task<DriveFileInfo> UploadResumableContentAsync(
        string uploadSessionUri,
        Stream content,
        long totalLength,
        CancellationToken cancellationToken = default);

    Task DeleteFileAsync(string accessToken, string driveFileId, CancellationToken cancellationToken = default);
}
