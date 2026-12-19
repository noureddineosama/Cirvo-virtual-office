using System.Reflection;
using Cirvo.Application.Behaviors;
using Cirvo.Application.Context;
using Cirvo.Application.Messaging;
using Cirvo.Domain.Results;
using Microsoft.Extensions.Caching.Hybrid;

namespace Cirvo.Application.Cqrs.Behaviors;

/// <summary>Opt-in query caching. Keys are always prefixed <c>t:{tenantId}:</c> (SRS §11, roadmap §4).</summary>
internal sealed class CachingBehavior<TRequest, TResponse>(HybridCache cache, ITenantContext tenantContext)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    private static readonly MethodInfo CachedMethod =
        typeof(CachingBehavior<TRequest, TResponse>).GetMethod(nameof(GetOrCreate), BindingFlags.NonPublic | BindingFlags.Instance)!;

    public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (request is not ICachedQuery cached || !ResultFactory.TryGetValueType(typeof(TResponse), out var valueType))
        {
            return next();
        }

        var key = $"t:{tenantContext.RequireTenantId()}:{cached.CacheKey}";
        var task = CachedMethod.MakeGenericMethod(valueType).Invoke(this, [key, cached.Expiration, next, cancellationToken]);
        return (Task<TResponse>)task!;
    }

    private async Task<TResponse> GetOrCreate<TValue>(
        string key, TimeSpan expiration, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var envelope = await cache.GetOrCreateAsync(
            key,
            async _ =>
            {
                var response = await next();
                return response.IsSuccess
                    ? new CacheEnvelope<TValue>(true, (TValue?)ResultFactory.GetValue(response), null)
                    : new CacheEnvelope<TValue>(false, default, response);
            },
            new HybridCacheEntryOptions { Expiration = expiration, LocalCacheExpiration = expiration },
            cancellationToken: cancellationToken);

        if (envelope.Succeeded)
        {
            return (TResponse)ResultFactory.Success(typeof(TResponse), envelope.Value);
        }

        await cache.RemoveAsync(key, cancellationToken);
        return (TResponse)(envelope.Failure as Result
            ?? ResultFactory.Failure<TResponse>(Error.Failure("cache.error", "Cached failure unavailable.")));
    }

    // Failures are never kept: a failed envelope is evicted immediately and the original result is not serialized.
    internal sealed record CacheEnvelope<TValue>(bool Succeeded, TValue? Value, [property: System.Text.Json.Serialization.JsonIgnore] object? Failure);
}
