using Cirvo.Infrastructure.Tenancy;
using Hangfire.Client;

namespace Cirvo.Infrastructure.Jobs;

/// <summary>Enqueue side: stamps the ambient tenant on the job as parameter <c>TenantId</c> (jobs carry ids, never tenant state).</summary>
internal sealed class TenantJobClientFilter : IClientFilter
{
    public const string Parameter = "TenantId";

    public void OnCreating(CreatingContext context)
    {
        if (AmbientTenant.Current is { } tenant)
        {
            context.SetJobParameter(Parameter, tenant.Value.ToString());
        }
    }

    public void OnCreated(CreatedContext context)
    {
    }
}
