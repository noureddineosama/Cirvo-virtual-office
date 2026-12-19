using Cirvo.Domain.Identifiers;

namespace Cirvo.Application.Context;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    UserId? UserId { get; }

    /// <summary>Permission claims resolved for the current request (never baked into long-lived tokens).</summary>
    IReadOnlySet<string> Permissions { get; }

    bool HasPermission(string permission);
}

public interface ITenantContext
{
    bool IsResolved { get; }

    TenantId? TenantId { get; }

    /// <summary>Returns the tenant or throws when none was resolved (fail closed).</summary>
    TenantId RequireTenantId();
}

/// <summary>Mutable side of the tenant context; only middleware, job filters and message middleware use it.</summary>
public interface ITenantContextAccessor : ITenantContext
{
    void Set(TenantId tenantId);

    void Clear();
}

public interface IIdempotencyKeyAccessor
{
    string? Key { get; set; }
}

/// <summary>Carries the correlation id for logs, outbox headers and jobs.</summary>
public interface ICorrelationContext
{
    string CorrelationId { get; set; }
}
