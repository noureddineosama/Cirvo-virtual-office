using Cirvo.Application.Common.Models;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>Google OAuth 2.0 (Authorization Code + PKCE, <c>drive.file</c> scope) boundary.</summary>
public interface IGoogleOAuthService
{
    string BuildAuthorizationUrl(string state, string codeChallenge, string redirectUri);

    Task<DriveTokenExchangeResult> ExchangeCodeAsync(string code, string codeVerifier, string redirectUri, CancellationToken cancellationToken = default);

    Task<string> RefreshAccessTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
}
