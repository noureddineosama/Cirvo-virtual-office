using Cirvo.Api.Extensions;

namespace Cirvo.Api;

/// <summary>Single composition root for the HTTP API layer.</summary>
public static class DependencyInjection
{
    public static IHostBuilder UseApiLogging(this IHostBuilder host) =>
        host.UseStructuredLogging();

    public static IServiceCollection AddApi(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        StartupConfigurationValidator.Validate(configuration, environment);
        return services
            .AddWebApi(configuration)
            .AddApiDocumentation()
            .AddJwtAuthentication(configuration, environment)
            .AddApiHealthChecks(configuration)
            .AddObservability(configuration);
    }

    public static WebApplication UseApi(this WebApplication app) =>
        app.UseApiPipeline();
}
