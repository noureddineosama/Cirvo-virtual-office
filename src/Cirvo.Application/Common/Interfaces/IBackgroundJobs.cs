using System.Linq.Expressions;
using Cirvo.Application.Common.Constants;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>Application port for background jobs. Jobs take ids only, are idempotent and run in the worker host.</summary>
public interface IBackgroundJobs
{
    /// <summary>Enqueues a job; the current tenant (if any) is captured automatically.</summary>
    string Enqueue<TJob>(Expression<Func<TJob, Task>> call, string queue = JobQueues.Default);

    /// <summary>Runs after <paramref name="delay"/>.</summary>
    string Schedule<TJob>(Expression<Func<TJob, Task>> call, TimeSpan delay, string queue = JobQueues.Default);
}
