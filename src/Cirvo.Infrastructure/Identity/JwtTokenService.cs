using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Cirvo.Infrastructure.Identity;

/// <summary>Issues 10-minute HS256 JWT access tokens and keyed SHA-256 digests for refresh tokens, OTPs, and device fingerprints.</summary>
internal sealed class JwtTokenService : IJwtTokenService
{
    private const string DevFallbackSigningKey = "development-only-signing-key-not-for-production-0123456789";
    private const string DevFallbackPepper = "cirvo-dev-only-password-pepper-never-use-in-production-0123456789";

    private readonly string _issuer;
    private readonly string _audience;
    private readonly SigningCredentials _signingCredentials;
    private readonly byte[] _hmacKey;
    private readonly TimeProvider _clock;
    private readonly AuthPolicySettings _policy;
    private readonly JsonWebTokenHandler _handler = new();

    public JwtTokenService(
        IConfiguration configuration,
        IOptions<AuthPolicySettings> policyOptions,
        IOptions<AuthCryptoOptions> cryptoOptions,
        TimeProvider clock)
    {
        var jwt = configuration.GetSection("Jwt");
        _issuer = jwt["Issuer"] ?? "cirvo";
        _audience = jwt["Audience"] ?? "cirvo-api";
        var signingKey = string.IsNullOrWhiteSpace(jwt["SigningKey"]) ? DevFallbackSigningKey : jwt["SigningKey"]!;
        _signingCredentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
            SecurityAlgorithms.HmacSha256);

        var pepper = string.IsNullOrWhiteSpace(cryptoOptions.Value.PasswordPepper)
            ? DevFallbackPepper
            : cryptoOptions.Value.PasswordPepper;
        _hmacKey = Encoding.UTF8.GetBytes(pepper);

        _policy = policyOptions.Value;
        _clock = clock;
    }

    public IssuedAccessToken IssueAccessToken(AccessTokenSubject subject)
    {
        var now = _clock.GetUtcNow();
        var lifetime = TimeSpan.FromMinutes(Math.Max(1, _policy.AccessTokenMinutes));
        var expiresAt = now + lifetime;

        var claims = new Dictionary<string, object>
        {
            [AuthClaimTypes.Subject] = subject.UserId.Value.ToString(),
            [AuthClaimTypes.SessionId] = subject.SessionId.Value.ToString(),
            [AuthClaimTypes.JwtId] = Guid.CreateVersion7().ToString(),
        };

        if (subject.OrganizationId is { } orgId)
        {
            claims[AuthClaimTypes.OrganizationId] = orgId.Value.ToString();
        }

        if (subject.Permissions.Count > 0)
        {
            claims[AuthClaimTypes.Permission] = subject.Permissions.ToArray();
        }

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _issuer,
            Audience = _audience,
            NotBefore = now.UtcDateTime,
            IssuedAt = now.UtcDateTime,
            Expires = expiresAt.UtcDateTime,
            Claims = claims,
            SigningCredentials = _signingCredentials,
        };

        var token = _handler.CreateToken(descriptor);
        return new IssuedAccessToken(token, expiresAt, (int)lifetime.TotalSeconds);
    }

    public string GenerateOpaqueToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Base64UrlEncoder.Encode(bytes);
    }

    public string HashSecret(string secret)
    {
        ArgumentException.ThrowIfNullOrEmpty(secret);
        var digest = HMACSHA256.HashData(_hmacKey, Encoding.UTF8.GetBytes(secret));
        return Convert.ToHexStringLower(digest);
    }

    public bool VerifySecret(string secret, string storedHash)
    {
        if (string.IsNullOrEmpty(secret) || string.IsNullOrEmpty(storedHash))
        {
            return false;
        }

        var computed = HashSecret(secret);
        return CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(computed),
            Encoding.ASCII.GetBytes(storedHash));
    }

    public string GenerateOtpCode() =>
        RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6", CultureInfo.InvariantCulture);
}
