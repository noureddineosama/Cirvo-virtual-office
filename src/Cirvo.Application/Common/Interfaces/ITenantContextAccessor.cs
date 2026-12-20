using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>Mutable side of the tenant context; only middleware, job filters and message middleware use it.</summary>
public interface ITenantContextAccessor : ITenantContext
{
    void Set(TenantId tenantId);

    void Clear();
}
