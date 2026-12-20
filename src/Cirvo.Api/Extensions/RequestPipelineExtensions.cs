using Cirvo.Api.Middleware;
using Cirvo.Infrastructure.Jobs;

namespace Cirvo.Api.Extensions;

/// <summary>HTTP middleware ordering and endpoint mapping.</summary>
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

        app.MapApiDocumentation();
        app.UseCirvoHangfireDashboard(app.Configuration, app.Environment);
        app.MapControllers();
        app.MapApiHealthChecks();
        return app;
    }
}
