using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Infrastructure.Tenancy;

/// <summary>
/// Scoped holder of the current tenant. Set by API middleware, the Hangfire job filter or message middleware, and mirrored
/// into <see cref="AmbientTenant"/> so code outside the DI scope (for example EF interceptors) can read it.
/// </summary>
internal sealed class TenantContext : ITenantContextAccessor, ITenantContext
{
    public bool IsResolved => TenantId is not null;

    public TenantId? TenantId { get; private set; }

    public TenantId RequireTenantId() =>
        TenantId ?? throw new InvalidOperationException("No tenant is resolved for the current scope (fail closed).");

    public void Set(TenantId tenantId)
    {
        if (tenantId.Value == Guid.Empty)
        {
            throw new ArgumentException("Tenant id cannot be empty.", nameof(tenantId));
        }

        TenantId = tenantId;
        AmbientTenant.Current = tenantId;
    }

    public void Clear()
    {
        TenantId = null;
        AmbientTenant.Current = null;
    }
}
