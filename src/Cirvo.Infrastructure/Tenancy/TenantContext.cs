using Cirvo.Application.Context;
using Cirvo.Domain.Identifiers;

namespace Cirvo.Infrastructure.Tenancy;

/// <summary>Scoped holder of the current tenant. Set by API middleware, Hangfire job filter or message middleware.</summary>
internal sealed class TenantContext : ITenantContextAccessor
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
    }

    public void Clear() => TenantId = null;
}

internal sealed class CorrelationContext : ICorrelationContext
{
    public string CorrelationId { get; set; } = Guid.NewGuid().ToString("N");
}

internal sealed class IdempotencyKeyAccessor : IIdempotencyKeyAccessor
{
    public string? Key { get; set; }
}

/// <summary>Cache / Redis key conventions. Every tenant-owned key is prefixed <c>t:{tenantId}:</c>.</summary>
public static class TenantKeys
{
    public static string For(TenantId tenantId, string key) => $"t:{tenantId}:{key}";

    public static string Workspace(TenantId tenantId, Guid workspaceId) => For(tenantId, $"w:{workspaceId}");
}
