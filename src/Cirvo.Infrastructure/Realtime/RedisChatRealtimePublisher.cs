using System.Text.Json;
using Cirvo.Application.Common.Interfaces;
using StackExchange.Redis;

namespace Cirvo.Infrastructure.Realtime;

/// <summary>Publishes chat messages over Redis Pub/Sub so World Server shards broadcast them in real time.</summary>
public sealed class RedisChatRealtimePublisher(IConnectionMultiplexer redis) : IChatRealtimePublisher
{
    public const string RedisChannelPattern = "cirvo:chat:*";

    public static string ChannelKey(Guid tenantId, Guid channelId) => $"cirvo:chat:t:{tenantId:N}:c:{channelId:N}";

    public Task PublishMessageAsync(ChatRealtimeEvent evt, CancellationToken cancellationToken = default)
    {
        var payload = JsonSerializer.Serialize(evt);
        return redis.GetSubscriber().PublishAsync(RedisChannel.Literal(ChannelKey(evt.TenantId, evt.ChannelId)), payload);
    }
}
