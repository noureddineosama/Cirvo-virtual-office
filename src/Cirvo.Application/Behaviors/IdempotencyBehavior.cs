using System.Text.Json;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Behaviors;

/// <summary>
/// Replays the stored result when the same Idempotency-Key is sent again for the same command type.
/// Only successful results are stored, so a failed attempt can be retried with the same key.
/// </summary>
internal sealed class IdempotencyBehavior<TRequest, TResponse>(IIdempotencyKeyAccessor keyAccessor, IIdempotencyStore store)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var key = keyAccessor.Key;
        if (request is not IIdempotentCommand || string.IsNullOrWhiteSpace(key))
        {
            return await next();
        }

        var name = typeof(TRequest).FullName!;
        var stored = await store.TryGetAsync(key, name, cancellationToken);
        if (stored is not null)
        {
            return (TResponse)Replay(stored);
        }

        var response = await next();
        if (response.IsSuccess)
        {
            await store.SaveAsync(key, name, Serialize(response), cancellationToken);
        }

        return response;
    }

    private static string Serialize(Result response) =>
        ResultFactory.TryGetValueType(typeof(TResponse), out _)
            ? JsonSerializer.Serialize(ResultFactory.GetValue(response))
            : "null";

    private static Result Replay(string json)
    {
        if (!ResultFactory.TryGetValueType(typeof(TResponse), out var valueType))
        {
            return Result.Success();
        }

        return ResultFactory.Success(typeof(TResponse), JsonSerializer.Deserialize(json, valueType));
    }
}
