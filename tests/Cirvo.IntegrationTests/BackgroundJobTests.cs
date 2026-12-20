using System.Net;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Infrastructure.Jobs;
using FluentAssertions;
using Hangfire;
using Microsoft.Extensions.DependencyInjection;

namespace Cirvo.IntegrationTests;

public class BackgroundJobTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static async Task Eventually(Func<Task<bool>> condition, int seconds = 30)
    {
        var deadline = DateTime.UtcNow.AddSeconds(seconds);
        while (DateTime.UtcNow < deadline)
        {
            if (await condition())
            {
                return;
            }

            await Task.Delay(200, TestContext.Current.CancellationToken);
        }

        throw new TimeoutException("Condition was not met in time.");
    }

    private Task<long> JobAudits(Guid tenant, string note) =>
        DatabaseSetup.ScalarAsync(factory.AppConnectionString, tenant, $"SELECT count(*) FROM app.audit_logs WHERE action = 'job.diagnostics' AND reason = '{note}'");

    [Fact]
    public async Task A_job_runs_in_the_tenant_it_was_enqueued_from()
    {
        const string note = "tenant-a-job";
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<ITenantContextAccessor>().Set(new TenantId(ApiFactory.TenantA));
            scope.ServiceProvider.GetRequiredService<IBackgroundJobs>().Enqueue<DiagnosticsJob>(j => j.RunAsync(note), JobQueues.Critical);
        }

        await Eventually(async () => await JobAudits(ApiFactory.TenantA, note) == 1);
        (await JobAudits(ApiFactory.TenantB, note)).Should().Be(0, "the job must not have run in another tenant");
    }

    [Fact]
    public async Task A_job_without_a_tenant_fails_closed()
    {
        string jobId;
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            // No tenant in this scope and the job is not a [PlatformJob]: it must never run "globally".
            jobId = scope.ServiceProvider.GetRequiredService<IBackgroundJobs>().Enqueue<DiagnosticsJob>(j => j.RunAsync("no-tenant"));
        }

        var monitoring = factory.Services.GetRequiredService<JobStorage>().GetMonitoringApi();
        await Eventually(() => Task.FromResult(monitoring.JobDetails(jobId)?.History.Any(h => h.StateName == "Failed") == true));

        var failure = monitoring.JobDetails(jobId)!.History.First(h => h.StateName == "Failed");
        failure.Data["ExceptionMessage"].Should().Contain("no tenant");
        (await DatabaseSetup.ScalarAsync(factory.OwnerConnectionString, null, "SELECT count(*) FROM app.audit_logs WHERE reason = 'no-tenant'")).Should().Be(0);
    }

    [Fact]
    public async Task The_job_dashboard_is_not_reachable_without_authorization()
    {
        var response = await factory.CreateClient().GetAsync("/hangfire", TestContext.Current.CancellationToken);

        response.StatusCode.Should().BeOneOf(HttpStatusCode.Unauthorized, HttpStatusCode.Forbidden);
    }
}
