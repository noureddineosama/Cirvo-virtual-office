using Cirvo.Application.Common.Models;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>Issues short-lived JWT access tokens and cryptographically random opaque tokens / OTP codes.</summary>
public interface IJwtTokenService
{
    IssuedAccessToken IssueAccessToken(AccessTokenSubject subject);

    /// <summary>Generates a 256-bit cryptographically random URL-safe token.</summary>
    string GenerateOpaqueToken();

    /// <summary>Returns a keyed SHA-256 hex digest suitable for storing tokens and OTP codes at rest.</summary>
    string HashSecret(string secret);

    /// <summary>Constant-time comparison of a plaintext secret against its stored digest.</summary>
    bool VerifySecret(string secret, string storedHash);

    /// <summary>Generates a 6-digit numeric OTP code using a CSPRNG.</summary>
    string GenerateOtpCode();
}
