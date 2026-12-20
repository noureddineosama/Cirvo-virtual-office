using Scalar.AspNetCore;

namespace Cirvo.Api.Extensions;

/// <summary>OpenAPI 3.0 document generation and Scalar interactive reference UI (non-production or explicitly enabled).</summary>
internal static class OpenApiExtensions
{
    public static IServiceCollection AddApiDocumentation(this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            options.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_0;
            options.AddDocumentTransformer((document, _, _) =>
            {
                // Pin the version segment so the published v1 document has concrete /api/v1/... paths.
                foreach (var (path, item) in document.Paths.ToList())
                {
                    if (!path.Contains("{version}", StringComparison.Ordinal))
                    {
                        continue;
                    }

                    document.Paths.Remove(path);
                    document.Paths[path.Replace("{version}", "1", StringComparison.Ordinal)] = item;
                    foreach (var operation in item.Operations?.Values.ToList() ?? [])
                    {
                        var versionParameters = operation.Parameters?.Where(p => p.Name == "version").ToList() ?? [];
                        foreach (var parameter in versionParameters)
                        {
                            operation.Parameters!.Remove(parameter);
                        }
                    }
                }

                return Task.CompletedTask;
            });
        });

        return services;
    }

    public static WebApplication MapApiDocumentation(this WebApplication app)
    {
        if (app.Environment.IsDevelopment() || app.Environment.IsStaging() || app.Configuration.GetValue<bool>("OpenApi:Enabled"))
        {
            app.MapOpenApi();
            app.MapScalarApiReference("/scalar");
        }

        return app;
    }
}
