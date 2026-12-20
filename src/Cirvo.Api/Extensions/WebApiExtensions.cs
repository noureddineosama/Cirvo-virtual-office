using Asp.Versioning;
using Cirvo.Api.Common;
using Cirvo.Api.Middleware;
using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Api.Extensions;

/// <summary>HTTP-surface services: controllers, problem details, exception handling, versioning and CORS.</summary>
internal static class WebApiExtensions
{
    public static IServiceCollection AddWebApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddSingleton<IApiProblemFactory, ApiProblemFactory>();
        services.AddSingleton<IRefreshTokenCookieStore, HttpRefreshTokenCookieStore>();
        services.AddSingleton<IClientRequestContext, HttpClientRequestContext>();

        services.AddControllers();
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddResponseCompression();

        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.ApiVersionReader = new UrlSegmentApiVersionReader();
            options.ReportApiVersions = true;
        }).AddMvc();

        var origins = configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];
        services.AddCors(options => options.AddDefaultPolicy(policy =>
            policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

        return services;
    }
}
