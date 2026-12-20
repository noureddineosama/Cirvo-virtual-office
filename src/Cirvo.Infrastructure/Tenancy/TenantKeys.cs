using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Infrastructure.Tenancy;

/// <summary>Cache / Redis key conventions. Every tenant-owned key is prefixed <c>t:{tenantId}:</c>.</summary>
public static class TenantKeys
{
    public static string For(TenantId tenantId, string key) => $"t:{tenantId}:{key}";

    public static string Workspace(TenantId tenantId, Guid workspaceId) => For(tenantId, $"w:{workspaceId}");
}
