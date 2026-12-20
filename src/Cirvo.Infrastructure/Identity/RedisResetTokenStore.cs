using System.Text.Json;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using StackExchange.Redis;

namespace Cirvo.Infrastructure.Identity;

/// <summary>Single-use password-reset tokens backed by Redis atomic GETDEL so a token can never be replayed.</summary>
internal sealed class RedisResetTokenStore(
    IConnectionMultiplexer redis,
    IJwtTokenService tokenService) : IResetTokenStore
{
    private static string Key(string hash) => $"auth:reset:{hash}";

    public async Task<string> IssueAsync(UserId userId, OtpChallengeId challengeId, TimeSpan ttl, CancellationToken cancellationToken = default)
    {
        var plain = tokenService.GenerateOpaqueToken();
        var hash = tokenService.HashSecret(plain);
        var payload = JsonSerializer.Serialize(new StoredPayload(userId.Value, challengeId.Value));

        await redis.GetDatabase().StringSetAsync(Key(hash), payload, ttl);
        return plain;
    }

    public async Task<ResetTokenPayload?> ConsumeAsync(string token, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return null;
        }

        var hash = tokenService.HashSecret(token);
        var raw = await redis.GetDatabase().StringGetDeleteAsync(Key(hash));
        if (raw.IsNullOrEmpty)
        {
            return null;
        }

        var stored = JsonSerializer.Deserialize<StoredPayload>(raw.ToString());
        return stored is null
            ? null
            : new ResetTokenPayload(new UserId(stored.UserId), new OtpChallengeId(stored.ChallengeId));
    }

    private sealed record StoredPayload(Guid UserId, Guid ChallengeId);
}
