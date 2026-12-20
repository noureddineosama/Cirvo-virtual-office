using System.Text.Json;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using StackExchange.Redis;

namespace Cirvo.Infrastructure.Redis;

/// <summary>Redis Streams-backed heartbeat buffer for batch folding into merged intervals.</summary>
public sealed class RedisHeartbeatStream(IConnectionMultiplexer redis) : IHeartbeatStream
{
    private const string StreamKey = "cirvo:attendance:heartbeats";
    private const string PayloadField = "payload";

    public async Task EnqueueAsync(HeartbeatStreamMessage message, CancellationToken cancellationToken = default)
    {
        var db = redis.GetDatabase();
        var json = JsonSerializer.Serialize(message);
        await db.StreamAddAsync(StreamKey, PayloadField, json, maxLength: 100_000, useApproximateMaxLength: true);
    }

    public async Task<IReadOnlyList<HeartbeatStreamRecord>> ReadBatchAsync(int maxCount = 200, CancellationToken cancellationToken = default)
    {
        var db = redis.GetDatabase();
        var entries = await db.StreamRangeAsync(StreamKey, minId: "-", maxId: "+", count: Math.Clamp(maxCount, 1, 1000));
        var results = new List<HeartbeatStreamRecord>(entries.Length);

        foreach (var entry in entries)
        {
            var raw = entry[PayloadField];
            if (raw.IsNullOrEmpty)
            {
                continue;
            }

            var message = JsonSerializer.Deserialize<HeartbeatStreamMessage>(raw.ToString());
            if (message is not null)
            {
                results.Add(new HeartbeatStreamRecord(entry.Id.ToString(), message));
            }
        }

        return results;
    }

    public async Task AcknowledgeAsync(IReadOnlyList<string> streamEntryIds, CancellationToken cancellationToken = default)
    {
        if (streamEntryIds.Count == 0)
        {
            return;
        }

        var db = redis.GetDatabase();
        var redisIds = streamEntryIds.Select(id => (RedisValue)id).ToArray();
        await db.StreamDeleteAsync(StreamKey, redisIds);
    }
}
