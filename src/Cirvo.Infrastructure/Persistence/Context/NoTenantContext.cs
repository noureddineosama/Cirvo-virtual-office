using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Infrastructure.Persistence.Context;

internal sealed class NoTenantContext : ITenantContext
{
    public bool IsResolved => false;

    public TenantId? TenantId => null;

    public TenantId RequireTenantId() => throw new InvalidOperationException("Design-time context has no tenant.");
}
