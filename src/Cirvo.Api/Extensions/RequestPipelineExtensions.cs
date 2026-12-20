using Cirvo.Api.Middleware;
using Cirvo.Infrastructure.Jobs;
using Scalar.AspNetCore;

namespace Cirvo.Api.Extensions;

/// <summary>Middleware ordering lives here so <c>Program.cs</c> reads as a table of contents.</summary>
internal static class RequestPipelineExtensions
{
    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        app.UseRequestLocalization(new RequestLocalizationOptions()
            .SetDefaultCulture("en")
            .AddSupportedCultures("en", "ar")
            .AddSupportedUICultures("en", "ar"));
        app.UseExceptionHandler();
        app.UseResponseCompression();
        app.UseMiddleware<SecurityHeadersMiddleware>();
        if (!app.Environment.IsDevelopment())
        {
            app.UseHsts();
        }

        app.UseCors();
        app.UseAuthentication();
        app.UseMiddleware<RequestContextMiddleware>();
        app.UseMiddleware<CurrentUserMiddleware>();
        app.UseAuthorization();

        app.MapApiReference();
        app.UseCirvoHangfireDashboard(app.Configuration, app.Environment);
        app.MapControllers();
        app.MapApiHealthChecks();
        return app;
    }

    private static void MapApiReference(this WebApplication app)
    {
        if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
        {
            app.MapOpenApi();
            app.MapScalarApiReference("/scalar");
        }
    }
}
