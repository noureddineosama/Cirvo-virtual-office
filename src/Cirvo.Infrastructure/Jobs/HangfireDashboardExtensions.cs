using System.Net;
using Hangfire;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Cirvo.Infrastructure.Jobs;

public static class HangfireDashboardExtensions
{
    /// <summary>Mounts the job dashboard at <c>/hangfire</c> when <c>Hangfire:DashboardEnabled</c> is true. Read-only outside development.</summary>
    public static IApplicationBuilder UseCirvoHangfireDashboard(this IApplicationBuilder app, IConfiguration configuration, IHostEnvironment environment)
    {
        if (!configuration.GetValue("Hangfire:DashboardEnabled", false))
        {
            return app;
        }

        var allowed = (configuration.GetSection("Hangfire:DashboardAllowedIps").Get<string[]>() ?? [])
            .Select(IPAddress.Parse).ToArray();
        return app.UseHangfireDashboard("/hangfire", new DashboardOptions
        {
            Authorization = [new HangfireDashboardAuthorization(allowed, environment.IsDevelopment())],
            IsReadOnlyFunc = _ => !environment.IsDevelopment(),
        });
    }
}
