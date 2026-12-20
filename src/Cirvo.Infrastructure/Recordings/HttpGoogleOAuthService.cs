using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Microsoft.Extensions.Options;

namespace Cirvo.Infrastructure.Recordings;

/// <summary>Google OAuth 2.0 Authorization Code + PKCE client (<c>drive.file</c> scope).</summary>
public sealed class HttpGoogleOAuthService(
    HttpClient httpClient,
    IOptions<GoogleDriveOptions> options) : IGoogleOAuthService
{
    public string BuildAuthorizationUrl(string state, string codeChallenge, string redirectUri)
    {
        var opts = options.Value;
        var query = string.Join('&',
            $"client_id={Uri.EscapeDataString(opts.ClientId)}",
            $"redirect_uri={Uri.EscapeDataString(redirectUri)}",
            "response_type=code",
            $"scope={Uri.EscapeDataString(opts.Scope)}",
            "access_type=offline",
            "prompt=consent",
            $"state={Uri.EscapeDataString(state)}",
            $"code_challenge={Uri.EscapeDataString(codeChallenge)}",
            "code_challenge_method=S256");

        return $"{opts.AuthorizationEndpoint}?{query}";
    }

    public async Task<DriveTokenExchangeResult> ExchangeCodeAsync(
        string code,
        string codeVerifier,
        string redirectUri,
        CancellationToken cancellationToken = default)
    {
        var opts = options.Value;
        using var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["code"] = code,
            ["client_id"] = opts.ClientId,
            ["client_secret"] = opts.ClientSecret,
            ["redirect_uri"] = redirectUri,
            ["grant_type"] = "authorization_code",
            ["code_verifier"] = codeVerifier,
        });

        using var response = await SendSafeAsync(
            () => httpClient.PostAsync(opts.TokenEndpoint, content, cancellationToken));

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw ParseOAuthError(response.StatusCode, body);
        }

        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;
        var accessToken = root.GetProperty("access_token").GetString()!;
        var refreshToken = root.TryGetProperty("refresh_token", out var rt) ? rt.GetString()! : string.Empty;
        var scope = root.TryGetProperty("scope", out var sc) ? sc.GetString() ?? opts.Scope : opts.Scope;

        var email = await FetchEmailAsync(accessToken, cancellationToken);
        return new DriveTokenExchangeResult(email, refreshToken, accessToken, scope);
    }

    public async Task<string> RefreshAccessTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var opts = options.Value;
        using var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["refresh_token"] = refreshToken,
            ["client_id"] = opts.ClientId,
            ["client_secret"] = opts.ClientSecret,
            ["grant_type"] = "refresh_token",
        });

        using var response = await SendSafeAsync(
            () => httpClient.PostAsync(opts.TokenEndpoint, content, cancellationToken));

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw ParseOAuthError(response.StatusCode, body);
        }

        using var doc = JsonDocument.Parse(body);
        return doc.RootElement.GetProperty("access_token").GetString()!;
    }

    private async Task<string> FetchEmailAsync(string accessToken, CancellationToken cancellationToken)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, options.Value.UserInfoEndpoint);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        using var res = await SendSafeAsync(() => httpClient.SendAsync(req, cancellationToken));
        if (!res.IsSuccessStatusCode)
        {
            return "drive-connected@google.com";
        }

        var json = await res.Content.ReadAsStringAsync(cancellationToken);
        using var doc = JsonDocument.Parse(json);
        return doc.RootElement.TryGetProperty("email", out var email)
            ? email.GetString() ?? "drive-connected@google.com"
            : "drive-connected@google.com";
    }

    private static async Task<HttpResponseMessage> SendSafeAsync(Func<Task<HttpResponseMessage>> send)
    {
        try
        {
            return await send();
        }
        catch (HttpRequestException ex)
        {
            throw new DriveApiException("Network error contacting Google OAuth.", isTransientNetwork: true, innerException: ex);
        }
    }

    private static DriveApiException ParseOAuthError(HttpStatusCode statusCode, string body)
    {
        string? code = null;
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("error", out var err))
            {
                code = err.GetString();
            }
        }
        catch (JsonException)
        {
        }

        return new DriveApiException($"Google OAuth error ({statusCode}): {code ?? body}", statusCode, code);
    }
}
