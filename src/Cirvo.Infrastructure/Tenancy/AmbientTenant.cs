using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Infrastructure.Tenancy;

/// <summary>
/// The tenant of the current async flow, readable from places that have no DI scope (Hangfire's client filter stamps it on every
/// job enqueued during a request or a message handler). The scoped <c>TenantContext</c> stays the source of truth.
/// </summary>
internal static class AmbientTenant
{
    private static readonly AsyncLocal<TenantId?> Holder = new();

    public static TenantId? Current
    {
        get => Holder.Value;
        set => Holder.Value = value;
    }
}
