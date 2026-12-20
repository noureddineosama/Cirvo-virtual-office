using System.Security.Cryptography;
using System.Text.Json;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using StackExchange.Redis;

namespace Cirvo.Infrastructure.Realtime;

/// <summary>Atomic single-use ticket store backed by Redis <c>GETDEL</c> (60s TTL).</summary>
public sealed class RedisRealtimeTicketStore(IConnectionMultiplexer redis) : IRealtimeTicketStore
{
    private static string Key(string ticket) => $"cirvo:rt:ticket:{ticket}";

    public async Task<string> IssueAsync(RealtimeTicketPayload payload, TimeSpan ttl, CancellationToken cancellationToken = default)
    {
        var ticket = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .TrimEnd('=').Replace('+', '-').Replace('/', '_');
        var json = JsonSerializer.Serialize(payload);
        await redis.GetDatabase().StringSetAsync(Key(ticket), json, ttl);
        return ticket;
    }

    public async Task<RealtimeTicketPayload?> ConsumeAsync(string ticket, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ticket))
        {
            return null;
        }

        var raw = await redis.GetDatabase().StringGetDeleteAsync(Key(ticket));
        if (raw.IsNullOrEmpty)
        {
            return null;
        }

        return JsonSerializer.Deserialize<RealtimeTicketPayload>(raw.ToString());
    }
}
