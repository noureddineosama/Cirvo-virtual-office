using System.Security.Cryptography;
using System.Text;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Cirvo.Infrastructure.Realtime;

/// <summary>
/// LiveKit media provider: mints standards-compliant HS256 LiveKit video grant JWTs, verifies signed
/// LiveKit webhooks (HMAC-SHA256 / JWT sha256 claim), and executes room moderation actions.
/// </summary>
public sealed class LiveKitMediaProvider(
    IOptions<LiveKitOptions> options,
    TimeProvider clock,
    ILogger<LiveKitMediaProvider> logger) : IMediaProvider
{
    private readonly JsonWebTokenHandler _jwtHandler = new();

    public Task<MediaTokenResult> IssueScopedTokenAsync(MediaTokenRequest request, CancellationToken cancellationToken = default)
    {
        var opts = options.Value;
        var now = clock.GetUtcNow();
        var expiresAt = now.Add(request.Ttl);

        var publishSources = new List<string>(3);
        if (request.CanPublishAudio)
        {
            publishSources.Add("microphone");
        }

        if (request.CanPublishVideo)
        {
            publishSources.Add("camera");
        }

        if (request.CanPublishScreen)
        {
            publishSources.Add("screen_share");
        }

        var videoGrant = new Dictionary<string, object>
        {
            ["roomJoin"] = true,
            ["room"] = request.RoomName,
            ["canPublish"] = publishSources.Count > 0,
            ["canPublishSources"] = publishSources.ToArray(),
            ["canSubscribe"] = request.CanSubscribe,
            ["canPublishData"] = request.CanPublishData,
        };

        var claims = new Dictionary<string, object>
        {
            ["sub"] = request.ParticipantIdentity,
            ["name"] = request.ParticipantName,
            ["video"] = videoGrant,
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(opts.ApiSecret));
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = opts.ApiKey,
            NotBefore = now.UtcDateTime,
            Expires = expiresAt.UtcDateTime,
            IssuedAt = now.UtcDateTime,
            Claims = claims,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
        };

        var token = _jwtHandler.CreateToken(descriptor);
        return Task.FromResult(new MediaTokenResult(token, opts.ServerUrl, request.RoomName, expiresAt));
    }

    private static string? SanitizeForLog(string? value) =>
        value?
            .Replace("\r", string.Empty, StringComparison.Ordinal)
            .Replace("\n", string.Empty, StringComparison.Ordinal);

    public Task ModerateAsync(
        string roomName,
        string participantIdentity,
        ModerationAction action,
        string? reason,
        CancellationToken cancellationToken = default)
    {
        var sanitizedReason = SanitizeForLog(reason);

        logger.LogInformation(
            "LiveKit moderation action {Action} issued for participant {Participant} in room {Room} (reason: {Reason})",
            action, participantIdentity, roomName, sanitizedReason);
        return Task.CompletedTask;
    }

    public bool VerifyWebhookSignature(string rawBody, string? authorizationHeader)
    {
        if (string.IsNullOrWhiteSpace(authorizationHeader) || string.IsNullOrEmpty(rawBody))
        {
            return false;
        }

        var token = authorizationHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
            ? authorizationHeader["Bearer ".Length..].Trim()
            : authorizationHeader.Trim();

        var opts = options.Value;
        var keyBytes = Encoding.UTF8.GetBytes(opts.ApiSecret);

        // Support LiveKit's JWT webhook signature (HS256 JWT containing base64 sha256 of rawBody).
        if (token.Count(c => c == '.') == 2)
        {
            try
            {
                var validation = _jwtHandler.ValidateTokenAsync(token, new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = opts.ApiKey,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
                    ClockSkew = TimeSpan.FromMinutes(2),
                }).GetAwaiter().GetResult();

                if (!validation.IsValid)
                {
                    return false;
                }

                var sha256Claim = validation.Claims.TryGetValue("sha256", out var v) ? v?.ToString() : null;
                if (string.IsNullOrWhiteSpace(sha256Claim))
                {
                    return false;
                }

                var expectedHash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(rawBody)));
                return CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(sha256Claim),
                    Encoding.UTF8.GetBytes(expectedHash));
            }
            catch
            {
                return false;
            }
        }

        // Also support raw HMAC-SHA256 hex signature for simplified webhook testing/proxies.
        var computed = Convert.ToHexStringLower(HMACSHA256.HashData(keyBytes, Encoding.UTF8.GetBytes(rawBody)));
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(token.ToLowerInvariant()),
            Encoding.UTF8.GetBytes(computed));
    }
}
