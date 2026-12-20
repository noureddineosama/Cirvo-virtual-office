using System.Collections.Concurrent;
using Cirvo.Application.Common.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Cirvo.Infrastructure.Dispatching;

/// <summary>
/// In-house dispatcher (ADR-003): one handler per request, behaviors resolved in registration order
/// (first registered = outermost). No reflection per call after the first request of a type.
/// </summary>
internal sealed class Sender(IServiceProvider serviceProvider) : ISender
{
    private static readonly ConcurrentDictionary<Type, object> Executors = new();

    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var executor = (RequestExecutor<TResponse>)Executors.GetOrAdd(request.GetType(), static requestType =>
            Activator.CreateInstance(typeof(RequestExecutor<,>).MakeGenericType(requestType, typeof(TResponse)))!);

        return executor.Execute(request, serviceProvider, cancellationToken);
    }

    private abstract class RequestExecutor<TResponse>
    {
        public abstract Task<TResponse> Execute(IRequest<TResponse> request, IServiceProvider sp, CancellationToken ct);
    }

    private sealed class RequestExecutor<TRequest, TResponse> : RequestExecutor<TResponse>
        where TRequest : IRequest<TResponse>
    {
        public override Task<TResponse> Execute(IRequest<TResponse> request, IServiceProvider sp, CancellationToken ct)
        {
            var handler = sp.GetRequiredService<IRequestHandler<TRequest, TResponse>>();
            var behaviors = sp.GetServices<IPipelineBehavior<TRequest, TResponse>>().ToArray();
            var typed = (TRequest)request;

            RequestHandlerDelegate<TResponse> pipeline = () => handler.Handle(typed, ct);
            for (var i = behaviors.Length - 1; i >= 0; i--)
            {
                var behavior = behaviors[i];
                var next = pipeline;
                pipeline = () => behavior.Handle(typed, next, ct);
            }

            return pipeline();
        }
    }
}
