using Asp.Versioning;
using Cirvo.Api.Common;
using Cirvo.Api.Middleware;

namespace Cirvo.Api.Extensions;

/// <summary>HTTP-surface services: controllers, versioning, CORS, errors, OpenAPI.</summary>
internal static class WebApiExtensions
{
    public static IServiceCollection AddWebApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IApiProblemFactory, ApiProblemFactory>();

        services.AddControllers();
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddOpenApi();
        services.AddResponseCompression();
        services.AddApiVersioning(o =>
        {
            o.DefaultApiVersion = new ApiVersion(1, 0);
            o.ApiVersionReader = new UrlSegmentApiVersionReader();
            o.ReportApiVersions = true;
        }).AddMvc();

        var origins = configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];
        services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));
        return services;
    }
}
