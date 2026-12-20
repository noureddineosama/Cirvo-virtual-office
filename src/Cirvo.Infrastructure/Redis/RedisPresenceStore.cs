using System.Globalization;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Infrastructure.Tenancy;
using StackExchange.Redis;

namespace Cirvo.Infrastructure.Redis;

/// <summary>Presence as a Redis hash per workspace: field = user id, value = <c>state|unixMilliseconds</c>.</summary>
internal sealed class RedisPresenceStore(IConnectionMultiplexer redis, TimeProvider timeProvider) : IPresenceStore
{
    private static readonly TimeSpan KeyTtl = TimeSpan.FromHours(12);

    private static string Key(TenantId tenant, Guid workspaceId) => TenantKeys.For(tenant, $"w:{workspaceId}:presence");

    public async Task SetAsync(TenantId tenant, Guid workspaceId, Guid userId, PresenceState state, CancellationToken cancellationToken = default)
    {
        var db = redis.GetDatabase();
        var key = Key(tenant, workspaceId);
        var value = $"{state}|{timeProvider.GetUtcNow().ToUnixTimeMilliseconds()}";
        await db.HashSetAsync(key, userId.ToString("N"), value);
        await db.KeyExpireAsync(key, KeyTtl);
    }

    public Task RemoveAsync(TenantId tenant, Guid workspaceId, Guid userId, CancellationToken cancellationToken = default) =>
        redis.GetDatabase().HashDeleteAsync(Key(tenant, workspaceId), userId.ToString("N"));

    public async Task<IReadOnlyList<PresenceEntry>> ListAsync(TenantId tenant, Guid workspaceId, TimeSpan staleAfter, CancellationToken cancellationToken = default)
    {
        var entries = await redis.GetDatabase().HashGetAllAsync(Key(tenant, workspaceId));
        var cutoff = timeProvider.GetUtcNow() - staleAfter;
        var result = new List<PresenceEntry>(entries.Length);

        foreach (var entry in entries)
        {
            var parts = entry.Value.ToString().Split('|');
            if (parts.Length == 2
                && Guid.TryParseExact(entry.Name.ToString(), "N", out var userId)
                && Enum.TryParse<PresenceState>(parts[0], out var state)
                && long.TryParse(parts[1], CultureInfo.InvariantCulture, out var millis))
            {
                var updated = DateTimeOffset.FromUnixTimeMilliseconds(millis);
                if (updated >= cutoff && state != PresenceState.Offline)
                {
                    result.Add(new PresenceEntry(userId, state, updated));
                }
            }
        }

        return result;
    }
}
