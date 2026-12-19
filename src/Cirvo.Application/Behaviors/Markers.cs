namespace Cirvo.Application.Behaviors;

/// <summary>Request needs a permission (checked server-side by AuthorizationBehavior, SRS §3).</summary>
public interface IRequirePermission
{
    string Permission { get; }
}

/// <summary>Command that is deduplicated by the Idempotency-Key header.</summary>
public interface IIdempotentCommand;

/// <summary>Query result cached (tenant-keyed) by CachingBehavior.</summary>
public interface ICachedQuery
{
    string CacheKey { get; }

    TimeSpan Expiration { get; }
}

/// <summary>Command that must not open a transaction (e.g. calls external systems only).</summary>
public interface INonTransactional;

/// <summary>Request that may run without an authenticated user (login, public endpoints).</summary>
public interface IAllowAnonymous;

/// <summary>Request that does not belong to a tenant (platform scope: registrations, platform admin).</summary>
public interface IPlatformScoped;
