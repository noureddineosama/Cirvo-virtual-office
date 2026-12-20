using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Features.Auth;

public sealed record LoginResult(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    int ExpiresInSeconds,
    UserSessionId SessionId);
