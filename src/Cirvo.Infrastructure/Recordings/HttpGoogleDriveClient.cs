using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Microsoft.Extensions.Options;

namespace Cirvo.Infrastructure.Recordings;

/// <summary>
/// Google Drive REST v3 client supporting <c>appProperties</c> idempotency lookup,
/// <c>Org / Year / Month</c> folder hierarchy creation, and resumable uploads.
/// </summary>
public sealed class HttpGoogleDriveClient(
    HttpClient httpClient,
    IOptions<GoogleDriveOptions> options) : IGoogleDriveClient
{
    public const string RecordingIdPropertyKey = "cirvo_recording_id";

    public async Task<DriveFileInfo?> FindFileByRecordingIdAsync(
        string accessToken,
        Guid recordingId,
        CancellationToken cancellationToken = default)
    {
        var query = $"appProperties has {{ key='{RecordingIdPropertyKey}' and value='{recordingId:N}' }} and trashed=false";
        var url = $"{options.Value.DriveApiBaseUrl}/files?q={Uri.EscapeDataString(query)}&fields=files(id,webViewLink)&pageSize=1";

        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        using var res = await SendSafeAsync(() => httpClient.SendAsync(req, cancellationToken));

        var body = await res.Content.ReadAsStringAsync(cancellationToken);
        if (!res.IsSuccessStatusCode)
        {
            throw ParseDriveError(res.StatusCode, body);
        }

        using var doc = JsonDocument.Parse(body);
        if (doc.RootElement.TryGetProperty("files", out var files) && files.GetArrayLength() > 0)
        {
            var first = files[0];
            var id = first.GetProperty("id").GetString()!;
            var link = first.TryGetProperty("webViewLink", out var wl) ? wl.GetString() : $"https://drive.google.com/file/d/{id}/view";
            return new DriveFileInfo(id, link);
        }

        return null;
    }

    public async Task<string> EnsureFolderPathAsync(
        string accessToken,
        string organizationName,
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        var orgFolderId = await EnsureFolderAsync(accessToken, organizationName, parentId: null, cancellationToken);
        var yearFolderId = await EnsureFolderAsync(accessToken, year.ToString("D4", CultureInfo.InvariantCulture), parentId: orgFolderId, cancellationToken);
        return await EnsureFolderAsync(accessToken, month.ToString("D2", CultureInfo.InvariantCulture), parentId: yearFolderId, cancellationToken);
    }

    public async Task<string> InitiateResumableUploadAsync(
        string accessToken,
        string folderId,
        string fileName,
        string contentType,
        Guid recordingId,
        CancellationToken cancellationToken = default)
    {
        var url = $"{options.Value.DriveUploadBaseUrl}/files?uploadType=resumable&fields=id,webViewLink";
        var metadata = JsonSerializer.Serialize(new
        {
            name = fileName,
            parents = new[] { folderId },
            appProperties = new Dictionary<string, string>
            {
                [RecordingIdPropertyKey] = recordingId.ToString("N"),
            },
        });

        using var req = new HttpRequestMessage(HttpMethod.Post, url);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        req.Headers.Add("X-Upload-Content-Type", contentType);
        req.Content = new StringContent(metadata, Encoding.UTF8, "application/json");

        using var res = await SendSafeAsync(() => httpClient.SendAsync(req, cancellationToken));
        if (!res.IsSuccessStatusCode)
        {
            var body = await res.Content.ReadAsStringAsync(cancellationToken);
            throw ParseDriveError(res.StatusCode, body);
        }

        var location = res.Headers.Location?.ToString()
            ?? (res.Headers.TryGetValues("Location", out var values) ? values.FirstOrDefault() : null);

        if (string.IsNullOrWhiteSpace(location))
        {
            throw new DriveApiException("Google Drive did not return a resumable upload Location header.", res.StatusCode);
        }

        return location;
    }

    public async Task<DriveFileInfo> UploadResumableContentAsync(
        string uploadSessionUri,
        Stream content,
        long totalLength,
        CancellationToken cancellationToken = default)
    {
        using var req = new HttpRequestMessage(HttpMethod.Put, uploadSessionUri);
        req.Content = new StreamContent(content);
        req.Content.Headers.ContentType = new MediaTypeHeaderValue("video/mp4");
        req.Content.Headers.ContentLength = totalLength;
        if (totalLength > 0)
        {
            req.Content.Headers.ContentRange = new ContentRangeHeaderValue(0, totalLength - 1, totalLength);
        }

        using var res = await SendSafeAsync(() => httpClient.SendAsync(req, cancellationToken));
        var body = await res.Content.ReadAsStringAsync(cancellationToken);
        if (!res.IsSuccessStatusCode)
        {
            throw ParseDriveError(res.StatusCode, body);
        }

        using var doc = JsonDocument.Parse(body);
        var id = doc.RootElement.GetProperty("id").GetString()!;
        var webLink = doc.RootElement.TryGetProperty("webViewLink", out var wl)
            ? wl.GetString()
            : $"https://drive.google.com/file/d/{id}/view";
        return new DriveFileInfo(id, webLink);
    }

    public async Task DeleteFileAsync(string accessToken, string driveFileId, CancellationToken cancellationToken = default)
    {
        var url = $"{options.Value.DriveApiBaseUrl}/files/{Uri.EscapeDataString(driveFileId)}";
        using var req = new HttpRequestMessage(HttpMethod.Delete, url);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        using var res = await SendSafeAsync(() => httpClient.SendAsync(req, cancellationToken));
        if (res.StatusCode == HttpStatusCode.NotFound)
        {
            return;
        }

        if (!res.IsSuccessStatusCode)
        {
            var body = await res.Content.ReadAsStringAsync(cancellationToken);
            throw ParseDriveError(res.StatusCode, body);
        }
    }

    private async Task<string> EnsureFolderAsync(
        string accessToken,
        string name,
        string? parentId,
        CancellationToken cancellationToken)
    {
        var escaped = name.Replace("'", "\\'", StringComparison.Ordinal);
        var parentClause = parentId is null ? string.Empty : $" and '{parentId}' in parents";
        var query = $"mimeType='application/vnd.google-apps.folder' and name='{escaped}'{parentClause} and trashed=false";
        var searchUrl = $"{options.Value.DriveApiBaseUrl}/files?q={Uri.EscapeDataString(query)}&fields=files(id)&pageSize=1";

        using (var searchReq = new HttpRequestMessage(HttpMethod.Get, searchUrl))
        {
            searchReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            using var searchRes = await SendSafeAsync(() => httpClient.SendAsync(searchReq, cancellationToken));
            var searchBody = await searchRes.Content.ReadAsStringAsync(cancellationToken);
            if (!searchRes.IsSuccessStatusCode)
            {
                throw ParseDriveError(searchRes.StatusCode, searchBody);
            }

            using var doc = JsonDocument.Parse(searchBody);
            if (doc.RootElement.TryGetProperty("files", out var files) && files.GetArrayLength() > 0)
            {
                return files[0].GetProperty("id").GetString()!;
            }
        }

        var createUrl = $"{options.Value.DriveApiBaseUrl}/files?fields=id";
        var payload = parentId is null
            ? JsonSerializer.Serialize(new { name, mimeType = "application/vnd.google-apps.folder" })
            : JsonSerializer.Serialize(new { name, mimeType = "application/vnd.google-apps.folder", parents = new[] { parentId } });

        using var createReq = new HttpRequestMessage(HttpMethod.Post, createUrl);
        createReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        createReq.Content = new StringContent(payload, Encoding.UTF8, "application/json");
        using var createRes = await SendSafeAsync(() => httpClient.SendAsync(createReq, cancellationToken));
        var createBody = await createRes.Content.ReadAsStringAsync(cancellationToken);
        if (!createRes.IsSuccessStatusCode)
        {
            throw ParseDriveError(createRes.StatusCode, createBody);
        }

        using var createdDoc = JsonDocument.Parse(createBody);
        return createdDoc.RootElement.GetProperty("id").GetString()!;
    }

    private static async Task<HttpResponseMessage> SendSafeAsync(Func<Task<HttpResponseMessage>> send)
    {
        try
        {
            return await send();
        }
        catch (HttpRequestException ex)
        {
            throw new DriveApiException("Network error communicating with Google Drive.", isTransientNetwork: true, innerException: ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new DriveApiException("Timeout communicating with Google Drive.", isTransientNetwork: true, innerException: ex);
        }
    }

    private static DriveApiException ParseDriveError(HttpStatusCode statusCode, string body)
    {
        string? reason = null;
        string? message = null;
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("error", out var error))
            {
                if (error.TryGetProperty("message", out var msg))
                {
                    message = msg.GetString();
                }

                if (error.TryGetProperty("errors", out var errors) && errors.GetArrayLength() > 0)
                {
                    if (errors[0].TryGetProperty("reason", out var r))
                    {
                        reason = r.GetString();
                    }
                }
            }
        }
        catch (JsonException)
        {
        }

        return new DriveApiException(message ?? $"Google Drive API error ({statusCode})", statusCode, reason);
    }
}
