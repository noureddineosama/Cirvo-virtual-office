using Cirvo.Application.Common.Interfaces;
using Cirvo.Infrastructure.Realtime;
using Cirvo.Infrastructure.Redis;
using Cirvo.WorldServer.Hubs;
using Cirvo.WorldServer.Services;

namespace Cirvo.WorldServer;

/// <summary>Composition root for the World Server SignalR host.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddWorldServer(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddCirvoRedis(configuration);
        services.AddSingleton<IRealtimeTicketStore, RedisRealtimeTicketStore>();
        services.AddSingleton<IHeartbeatStream, RedisHeartbeatStream>();
        services.AddSingleton<WorkspaceShardManager>();
        services.AddHostedService<ChatRedisSubscriberService>();

        services.AddSignalR(options =>
        {
            options.EnableDetailedErrors = false;
            options.MaximumReceiveMessageSize = 32 * 1024;
            options.KeepAliveInterval = TimeSpan.FromSeconds(15);
            options.ClientTimeoutInterval = TimeSpan.FromSeconds(45);
        });

        services.AddHealthChecks();
        return services;
    }

    public static WebApplication UseWorldServer(this WebApplication app)
    {
        app.MapHealthChecks("/health/live");
        app.MapHealthChecks("/health/ready");
        app.MapHub<WorldHub>("/hubs/world");
        return app;
    }
}
