using Cirvo.Api.Extensions;

namespace Cirvo.Api;

public static class DependencyInjection
{
    /// <summary>Registers everything the HTTP host itself owns: controllers, authentication, health checks and observability.</summary>
    public static IServiceCollection AddApi(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment) =>
        services
            .AddWebApi(configuration)
            .AddJwtAuthentication(configuration, environment)
            .AddApiHealthChecks(configuration)
            .AddObservability(configuration);
}
