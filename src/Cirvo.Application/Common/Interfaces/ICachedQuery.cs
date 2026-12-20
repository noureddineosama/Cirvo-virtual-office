namespace Cirvo.Application.Common.Interfaces;

/// <summary>Query result cached (tenant-keyed) by CachingBehavior.</summary>
public interface ICachedQuery
{
    string CacheKey { get; }

    TimeSpan Expiration { get; }
}
