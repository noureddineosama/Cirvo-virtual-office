using System.Text.Json;
using Cirvo.Application.Common.Interfaces;
using Cirvo.WorldServer.Contracts;
using Cirvo.WorldServer.Hubs;
using Microsoft.AspNetCore.SignalR;
using StackExchange.Redis;

namespace Cirvo.WorldServer.Services;

/// <summary>
/// Bridges REST-API chat messages published over Redis Pub/Sub into connected SignalR clients in real time.
/// </summary>
public sealed class ChatRedisSubscriberService(
    IConnectionMultiplexer redis,
    IHubContext<WorldHub, IWorldHubClient> hubContext,
    ILogger<ChatRedisSubscriberService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var subscriber = redis.GetSubscriber();
        await subscriber.SubscribeAsync(RedisChannel.Pattern("cirvo:chat:*"), async (_, value) =>
        {
            if (value.IsNullOrEmpty)
            {
                return;
            }

            try
            {
                var evt = JsonSerializer.Deserialize<ChatRealtimeEvent>(value.ToString());
                if (evt is null)
                {
                    return;
                }

                var group = WorldHub.ChannelGroupName(evt.TenantId, evt.ChannelId);
                await hubContext.Clients.Group(group).MessageReceived(
                    new ChatMessageDto(evt.ChannelId, evt.MessageId, evt.SenderMemberId, evt.Body, evt.SentAt, evt.EditedAt, evt.IsDeleted));
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to fan out Redis chat message to SignalR");
            }
        });

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
