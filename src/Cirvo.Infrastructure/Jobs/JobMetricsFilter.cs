using System.Diagnostics;
using System.Diagnostics.Metrics;
using Cirvo.Application.Common.Constants;
using Hangfire.Server;

namespace Cirvo.Infrastructure.Jobs;

/// <summary>Job metrics for dashboards and alerts: executions, failures and duration per job type and queue.</summary>
internal sealed class JobMetricsFilter : IServerFilter
{
    public static readonly Meter Meter = new("Cirvo.Jobs");
    private static readonly Counter<long> Executed = Meter.CreateCounter<long>("cirvo.jobs.executed");
    private static readonly Counter<long> Failed = Meter.CreateCounter<long>("cirvo.jobs.failed");
    private static readonly Histogram<double> Duration = Meter.CreateHistogram<double>("cirvo.jobs.duration", unit: "ms");

    public void OnPerforming(PerformingContext context) => context.Items["cirvo.job.stopwatch"] = Stopwatch.StartNew();

    public void OnPerformed(PerformedContext context)
    {
        var tags = new TagList
        {
            { "job", context.BackgroundJob.Job.Type.Name },
            { "queue", context.BackgroundJob.Job.Queue ?? JobQueues.Default },
        };

        Executed.Add(1, tags);
        if (context.Exception is not null && !context.ExceptionHandled)
        {
            Failed.Add(1, tags);
        }

        if (context.Items.TryGetValue("cirvo.job.stopwatch", out var value) && value is Stopwatch stopwatch)
        {
            Duration.Record(stopwatch.Elapsed.TotalMilliseconds, tags);
        }
    }
}
