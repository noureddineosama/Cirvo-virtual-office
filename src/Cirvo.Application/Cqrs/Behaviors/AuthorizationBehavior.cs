using Cirvo.Application.Behaviors;
using Cirvo.Application.Context;
using Cirvo.Application.Messaging;
using Cirvo.Application.Security;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Cqrs.Behaviors;

/// <summary>Server-side permission check on every request (SRS §3: hiding a button is never the security).</summary>
internal sealed class AuthorizationBehavior<TRequest, TResponse>(ICurrentUser currentUser, IPermissionEvaluator permissions)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (request is IAllowAnonymous)
        {
            return await next();
        }

        if (!currentUser.IsAuthenticated)
        {
            return ResultFactory.Failure<TResponse>(Error.Unauthorized("auth.unauthenticated", "Authentication is required."));
        }

        if (request is IRequirePermission required && !await permissions.HasPermissionAsync(required.Permission, cancellationToken))
        {
            return ResultFactory.Failure<TResponse>(Error.Forbidden("auth.forbidden", "You do not have permission to do this."));
        }

        return await next();
    }
}
