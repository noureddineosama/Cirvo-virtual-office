using System.Collections.Concurrent;
using System.Reflection;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Common.Helpers;

/// <summary>Builds failed/successful <see cref="Result"/> instances for an arbitrary response type in behaviors.</summary>
internal static class ResultFactory
{
    private static readonly ConcurrentDictionary<Type, Func<Error, object>> Failures = new();

    public static TResponse Failure<TResponse>(Error error)
    {
        var factory = Failures.GetOrAdd(typeof(TResponse), static type =>
        {
            if (type == typeof(Result))
            {
                return e => Result.Failure(e);
            }

            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Result<>))
            {
                var method = typeof(Result).GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .Single(m => m is { Name: nameof(Result.Failure), IsGenericMethodDefinition: true })
                    .MakeGenericMethod(type.GetGenericArguments()[0]);
                return e => method.Invoke(null, [e])!;
            }

            throw new InvalidOperationException($"Pipeline behaviors require Result or Result<T> responses, got {type}.");
        });

        return (TResponse)factory(error);
    }

    public static bool TryGetValueType(Type responseType, out Type valueType)
    {
        if (responseType.IsGenericType && responseType.GetGenericTypeDefinition() == typeof(Result<>))
        {
            valueType = responseType.GetGenericArguments()[0];
            return true;
        }

        valueType = typeof(void);
        return false;
    }

    public static Result Success(Type responseType, object? value)
    {
        if (!TryGetValueType(responseType, out var valueType))
        {
            return Result.Success();
        }

        var method = typeof(Result).GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Single(m => m is { Name: nameof(Result.Success), IsGenericMethodDefinition: true })
            .MakeGenericMethod(valueType);
        return (Result)method.Invoke(null, [value])!;
    }

    public static object? GetValue(Result result) =>
        result.GetType().GetProperty(nameof(Result<int>.Value))!.GetValue(result);
}
