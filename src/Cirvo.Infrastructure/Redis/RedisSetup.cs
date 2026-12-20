using Cirvo.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace Cirvo.Infrastructure.Redis;

public static class RedisSetup
{
    /// <summary>
    /// Redis platform: one shared multiplexer, the L2 for <c>HybridCache</c>, presence, streams with consumer groups and the
    /// sliding-window rate limiter. Connects lazily and keeps retrying (<c>abortConnect=false</c>), so the API starts even when
    /// Redis is briefly unavailable; readiness reports it.
    /// </summary>
    internal static IServiceCollection AddCirvoRedis(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Redis");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return services;
        }

        services.AddSingleton<IConnectionMultiplexer>(_ =>
        {
            var options = ConfigurationOptions.Parse(connectionString);
            options.AbortOnConnectFail = false;
            options.ClientName = "cirvo";
            return ConnectionMultiplexer.Connect(options);
        });
        services.AddStackExchangeRedisCache(o => o.Configuration = connectionString);

        services.AddSingleton<IPresenceStore, RedisPresenceStore>();
        services.AddSingleton<ISignalStream, RedisSignalStream>();
        services.AddSingleton<IRateLimiter, RedisRateLimiter>();
        return services;
    }
}
