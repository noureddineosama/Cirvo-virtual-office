using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Behaviors;

/// <summary>
/// Owns the database transaction of the request.
/// Commands: handler + SaveChanges + domain events + outbox in ONE transaction; rolled back when the result is a failure.
/// Queries: a short read transaction so the tenant GUC (<c>set_config(..., true)</c>) is applied and RLS filters rows.
/// </summary>
internal sealed class TransactionBehavior<TRequest, TResponse>(IUnitOfWork unitOfWork, IIntegrationEventPublisher publisher)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    private static readonly bool IsCommand = CqrsTypes.IsCommand(typeof(TRequest));

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (request is INonTransactional)
        {
            return await next();
        }

        var result = await unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var response = await next();
                if (IsCommand && response.IsSuccess)
                {
                    await unitOfWork.SaveChangesAsync(ct);
                }

                return response;
            },
            commitWhen: response => response.IsSuccess,
            cancellationToken);

        if (IsCommand && result.IsSuccess)
        {
            await publisher.FlushAsync(cancellationToken);
        }

        return result;
    }
}

internal static class CqrsTypes
{
    public static bool IsCommand(Type requestType) =>
        requestType.GetInterfaces().Any(i =>
            i == typeof(ICommand) || (i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICommand<>)));
}
