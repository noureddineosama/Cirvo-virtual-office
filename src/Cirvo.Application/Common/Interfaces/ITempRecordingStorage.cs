namespace Cirvo.Application.Common.Interfaces;

/// <summary>Temporary object storage (S3/MinIO-compatible) holding LiveKit Egress output until uploaded to Google Drive (ADR-005).</summary>
public interface ITempRecordingStorage
{
    Task<string> PutAsync(string objectKey, Stream content, CancellationToken cancellationToken = default);

    Task<Stream> OpenReadAsync(string objectKey, CancellationToken cancellationToken = default);

    Task<long> GetLengthAsync(string objectKey, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(string objectKey, CancellationToken cancellationToken = default);

    Task DeleteAsync(string objectKey, CancellationToken cancellationToken = default);
}
