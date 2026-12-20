using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Common.Interfaces;

public interface ITenantContext
{
    bool IsResolved { get; }

    TenantId? TenantId { get; }

    /// <summary>Returns the tenant or throws when none was resolved (fail closed).</summary>
    TenantId RequireTenantId();
}
