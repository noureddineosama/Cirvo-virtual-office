using Cirvo.Application.Common.Interfaces;
using Microsoft.Extensions.Options;

namespace Cirvo.Infrastructure.Recordings;

/// <summary>Local/volume-backed temporary recording storage implementing the S3-compatible <see cref="ITempRecordingStorage"/> boundary.</summary>
public sealed class LocalTempRecordingStorage(IOptions<GoogleDriveOptions> options) : ITempRecordingStorage
{
    private string Root => options.Value.TempStoragePath;

    public async Task<string> PutAsync(string objectKey, Stream content, CancellationToken cancellationToken = default)
    {
        var fullPath = ResolveSafePath(objectKey);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        await using var file = File.Create(fullPath);
        await content.CopyToAsync(file, cancellationToken);
        return objectKey;
    }

    public Task<Stream> OpenReadAsync(string objectKey, CancellationToken cancellationToken = default)
    {
        var fullPath = ResolveSafePath(objectKey);
        Stream stream = File.OpenRead(fullPath);
        return Task.FromResult(stream);
    }

    public Task<long> GetLengthAsync(string objectKey, CancellationToken cancellationToken = default)
    {
        var fullPath = ResolveSafePath(objectKey);
        return Task.FromResult(new FileInfo(fullPath).Length);
    }

    public Task<bool> ExistsAsync(string objectKey, CancellationToken cancellationToken = default) =>
        Task.FromResult(File.Exists(ResolveSafePath(objectKey)));

    public Task DeleteAsync(string objectKey, CancellationToken cancellationToken = default)
    {
        var fullPath = ResolveSafePath(objectKey);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }

    private string ResolveSafePath(string objectKey)
    {
        var rootFull = Path.GetFullPath(Root);
        var combined = Path.GetFullPath(Path.Combine(rootFull, objectKey.Replace('/', Path.DirectorySeparatorChar)));
        if (!combined.StartsWith(rootFull, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Invalid object key path.");
        }

        return combined;
    }
}
