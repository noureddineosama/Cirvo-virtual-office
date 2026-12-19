using Cirvo.Application.Behaviors;
using Cirvo.Application.Messaging;
using Cirvo.Application.Persistence;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Cqrs.Behaviors;

/// <summary>
/// Owns the database transaction of the request.
/// Commands: handler + SaveChanges + domain events + outbox in ONE transaction; rolled back when the result is a failure.
/// Queries: a short read transaction so the tenant GUC (<c>set_config(..., true)</c>) is applied and RLS filters rows.
/// </summary>
internal sealed class TransactionBehavior<TRequest, TResponse>(IUnitOfWork unitOfWork)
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

        return await unitOfWork.ExecuteInTransactionAsync(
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
    }
}

internal static class CqrsTypes
{
    public static bool IsCommand(Type requestType) =>
        requestType.GetInterfaces().Any(i =>
            i == typeof(ICommand) || (i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICommand<>)));
}
