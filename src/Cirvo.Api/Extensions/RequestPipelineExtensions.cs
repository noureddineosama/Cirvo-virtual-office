using Cirvo.Api.Middleware;
using Cirvo.Application.Common.Interfaces;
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
        if (!app.Environment.IsProduction() && app.Configuration.GetValue<bool>("DevTools:Enabled"))
        {
            app.MapGet("/api/v1/dev/last-otp", (string phone, IDevOtpStore store) =>
                store.GetLast(phone) is { } record
                    ? Results.Ok(record)
                    : Results.NotFound())
                .AllowAnonymous()
                .ExcludeFromDescription();
        }

        app.MapApiHealthChecks();
        return app;
    }
}
