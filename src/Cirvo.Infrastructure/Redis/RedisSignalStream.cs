using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Infrastructure.Tenancy;
using StackExchange.Redis;

namespace Cirvo.Infrastructure.Redis;

/// <summary>Redis Streams with consumer groups. Bounded (approximate MAXLEN) so a stalled consumer cannot exhaust memory.</summary>
internal sealed class RedisSignalStream(IConnectionMultiplexer redis) : ISignalStream
{
    private const int MaxLength = 100_000;

    private static string Key(TenantId tenant, string stream) => TenantKeys.For(tenant, $"stream:{stream}");

    public async Task<string> PublishAsync(TenantId tenant, string stream, IReadOnlyDictionary<string, string> fields, CancellationToken cancellationToken = default)
    {
        var entries = fields.Select(f => new NameValueEntry(f.Key, f.Value)).ToArray();
        var id = await redis.GetDatabase().StreamAddAsync(Key(tenant, stream), entries, maxLength: MaxLength, useApproximateMaxLength: true);
        return id.ToString();
    }

    public async Task EnsureGroupAsync(TenantId tenant, string stream, string group, CancellationToken cancellationToken = default)
    {
        try
        {
            await redis.GetDatabase().StreamCreateConsumerGroupAsync(Key(tenant, stream), group, StreamPosition.NewMessages, createStream: true);
        }
        catch (RedisServerException e) when (e.Message.StartsWith("BUSYGROUP", StringComparison.Ordinal))
        {
            // The group already exists: creating it is idempotent.
        }
    }

    public async Task<IReadOnlyList<StreamMessage>> ReadAsync(TenantId tenant, string stream, string group, string consumer, int count, CancellationToken cancellationToken = default)
    {
        var db = redis.GetDatabase();
        var key = Key(tenant, stream);

        // Pending first ("0"): messages delivered to this consumer but never acknowledged are retried before new ones.
        var entries = await db.StreamReadGroupAsync(key, group, consumer, "0", count);
        if (entries.Length == 0)
        {
            entries = await db.StreamReadGroupAsync(key, group, consumer, ">", count);
        }

        return entries
            .Select(e => new StreamMessage(e.Id.ToString(), e.Values.ToDictionary(v => v.Name.ToString(), v => v.Value.ToString())))
            .ToList();
    }

    public Task AcknowledgeAsync(TenantId tenant, string stream, string group, IEnumerable<string> messageIds, CancellationToken cancellationToken = default) =>
        redis.GetDatabase().StreamAcknowledgeAsync(Key(tenant, stream), group, messageIds.Select(id => (RedisValue)id).ToArray());
}
