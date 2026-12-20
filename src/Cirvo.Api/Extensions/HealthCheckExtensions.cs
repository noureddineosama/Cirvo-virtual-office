using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace Cirvo.Api.Extensions;

/// <summary>Liveness answers "is the process up"; readiness answers "can it serve traffic" (database + Redis must be reachable).</summary>
internal static class HealthCheckExtensions
{
    private const string ReadyTag = "ready";

    public static IServiceCollection AddApiHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        var health = services.AddHealthChecks()
            .AddNpgSql(configuration.GetConnectionString("Postgres")!, name: "postgres", tags: [ReadyTag]);
        if (configuration.GetConnectionString("Redis") is { Length: > 0 } redisConnection)
        {
            health.AddRedis(redisConnection, name: "redis", tags: [ReadyTag]);
        }

        return services;
    }

    public static IEndpointRouteBuilder MapApiHealthChecks(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
        endpoints.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains(ReadyTag) });
        return endpoints;
    }
}
