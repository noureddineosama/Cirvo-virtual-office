using System.Linq.Expressions;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cirvo.Infrastructure.Jobs;

public static class HangfireSetup
{
    public const string Schema = "hangfire";

    /// <summary>
    /// Hangfire client: PostgreSQL storage in schema <c>hangfire</c>, tenant captured on enqueue and restored on execution
    /// (job activator), a global retry policy (5 attempts, growing delay, then Failed) and job metrics.
    /// </summary>
    internal static IServiceCollection AddCirvoHangfire(this IServiceCollection services, string connectionString)
    {
        RegisterGlobalFilters();

        // The activator comes from DI (not from Hangfire's static configuration) so each host uses its own service scopes.
        services.AddSingleton<JobActivator>(sp => new TenantAwareJobActivator(sp.GetRequiredService<IServiceScopeFactory>()));

        services.AddHangfire(configuration => configuration
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UsePostgreSqlStorage(
                options => options.UseNpgsqlConnection(connectionString),
                new PostgreSqlStorageOptions { SchemaName = Schema, PrepareSchemaIfNecessary = true, QueuePollInterval = TimeSpan.FromSeconds(1) }));

        services.AddSingleton<IBackgroundJobs, HangfireBackgroundJobs>();
        return services;
    }

    private static readonly Lock FilterLock = new();
    private static bool _filtersRegistered;

    /// <summary>
    /// Hangfire keeps filters in a static collection, so they are registered exactly once per process, under a lock
    /// (a second host in the same process, e.g. in tests, must not mutate the collection while jobs are running).
    /// </summary>
    private static void RegisterGlobalFilters()
    {
        lock (FilterLock)
        {
            if (_filtersRegistered)
            {
                return;
            }

            // Replace Hangfire's default 10-attempt policy with ours.
            foreach (var filter in GlobalJobFilters.Filters.Where(f => f.Instance is AutomaticRetryAttribute).ToList())
            {
                GlobalJobFilters.Filters.Remove(filter.Instance);
            }

            GlobalJobFilters.Filters.Add(new AutomaticRetryAttribute
            {
                Attempts = 5,
                DelaysInSeconds = [10, 30, 120, 600, 1800],
                LogEvents = true,
                OnAttemptsExceeded = AttemptsExceededAction.Fail,
            });
            GlobalJobFilters.Filters.Add(new TenantJobClientFilter());
            GlobalJobFilters.Filters.Add(new JobMetricsFilter());
            _filtersRegistered = true;
        }
    }

    /// <summary>Starts a Hangfire server inside this process (switched by <c>Hangfire:Server:Enabled</c>).</summary>
    public static IServiceCollection AddCirvoJobServer(this IServiceCollection services, string serverName, int workerCount = 0)
    {
        services.AddHangfireServer(options =>
        {
            options.ServerName = serverName;
            options.Queues = JobQueues.All;
            if (workerCount > 0)
            {
                options.WorkerCount = workerCount;
            }
        });
        return services;
    }

    public static bool ServerEnabled(this IConfiguration configuration) => configuration.GetValue<bool>("Hangfire:Server:Enabled");
}

internal sealed class HangfireBackgroundJobs(IBackgroundJobClient client) : IBackgroundJobs
{
    public string Enqueue<TJob>(Expression<Func<TJob, Task>> call, string queue = JobQueues.Default) =>
        client.Create(Hangfire.Common.Job.FromExpression(call, queue), new Hangfire.States.EnqueuedState(queue));

    public string Schedule<TJob>(Expression<Func<TJob, Task>> call, TimeSpan delay, string queue = JobQueues.Default) =>
        client.Create(Hangfire.Common.Job.FromExpression(call, queue), new Hangfire.States.ScheduledState(delay));
}
