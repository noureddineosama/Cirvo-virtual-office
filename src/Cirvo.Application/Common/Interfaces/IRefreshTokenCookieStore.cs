namespace Cirvo.Application.Common.Interfaces;

/// <summary>Reads, writes, and clears the HttpOnly refresh-token cookie without exposing HTTP details to Application handlers.</summary>
public interface IRefreshTokenCookieStore
{
    string? Read();

    void Write(string token, DateTimeOffset expiresAt);

    void Clear();
}
