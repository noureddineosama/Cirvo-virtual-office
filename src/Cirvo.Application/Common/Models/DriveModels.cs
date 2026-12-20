namespace Cirvo.Application.Common.Models;

public sealed record DriveFileInfo(string FileId, string? WebViewLink);

public sealed record DriveTokenExchangeResult(
    string AccountEmail,
    string RefreshToken,
    string AccessToken,
    string Scopes);

public sealed record DriveOAuthStatePayload(
    Guid TenantId,
    Guid MemberId,
    string CodeVerifier,
    string RedirectUri,
    DateTimeOffset ExpiresAt);
