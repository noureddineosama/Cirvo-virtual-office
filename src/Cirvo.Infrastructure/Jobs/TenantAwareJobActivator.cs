using System.Reflection;
using Cirvo.Application.Common.Attributes;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Hangfire;
using Microsoft.Extensions.DependencyInjection;

namespace Cirvo.Infrastructure.Jobs;

/// <summary>
/// Execution side: builds the DI scope of every job and restores the tenant (and so row-level security) from the job
/// parameter. A job without a tenant fails closed unless it is marked <see cref="PlatformJobAttribute"/>.
/// </summary>
internal sealed class TenantAwareJobActivator(IServiceScopeFactory scopeFactory) : JobActivator
{
    public override JobActivatorScope BeginScope(JobActivatorContext context)
    {
        var scope = scopeFactory.CreateScope();
        try
        {
            var raw = context.GetJobParameter<string>(TenantJobClientFilter.Parameter);
            if (Guid.TryParse(raw, out var id) && id != Guid.Empty)
            {
                scope.ServiceProvider.GetRequiredService<ITenantContextAccessor>().Set(new TenantId(id));
            }
            else if (!IsPlatformJob(context.BackgroundJob.Job))
            {
                throw new InvalidOperationException(
                    $"Job {context.BackgroundJob.Job.Type.Name}.{context.BackgroundJob.Job.Method.Name} has no tenant and is not a [PlatformJob]; refusing to run it (fail closed).");
            }
        }
        catch
        {
            scope.Dispose();
            throw;
        }

        return new TenantScope(scope);
    }

    private static bool IsPlatformJob(Hangfire.Common.Job job) =>
        job.Method.GetCustomAttribute<PlatformJobAttribute>() is not null || job.Type.GetCustomAttribute<PlatformJobAttribute>() is not null;

    private sealed class TenantScope(IServiceScope scope) : JobActivatorScope
    {
        public override object Resolve(Type type) => ActivatorUtilities.GetServiceOrCreateInstance(scope.ServiceProvider, type);

        public override void DisposeScope() => scope.Dispose();
    }
}
