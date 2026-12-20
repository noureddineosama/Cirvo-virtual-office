using System.Text.Json;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using StackExchange.Redis;

namespace Cirvo.Infrastructure.Recordings;

internal sealed class RedisDriveOAuthStateStore(IConnectionMultiplexer redis) : IDriveOAuthStateStore
{
    private static string Key(string state) => $"cirvo:drive:oauth:{state}";

    public Task SaveAsync(string state, DriveOAuthStatePayload payload, TimeSpan ttl, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(payload);
        return redis.GetDatabase().StringSetAsync(Key(state), json, ttl);
    }

    public async Task<DriveOAuthStatePayload?> ConsumeAsync(string state, CancellationToken cancellationToken = default)
    {
        var raw = await redis.GetDatabase().StringGetDeleteAsync(Key(state));
        if (raw.IsNullOrEmpty)
        {
            return null;
        }

        return JsonSerializer.Deserialize<DriveOAuthStatePayload>(raw.ToString());
    }
}
