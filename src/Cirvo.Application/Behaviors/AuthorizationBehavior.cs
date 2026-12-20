using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Behaviors;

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
            return ResultFactory.Failure<TResponse>(Error.Unauthorized(ErrorCodes.Auth.Unauthenticated, "Authentication is required."));
        }

        if (request is IRequirePermission required && !await permissions.HasPermissionAsync(required.Permission, cancellationToken))
        {
            return ResultFactory.Failure<TResponse>(Error.Forbidden(ErrorCodes.Auth.Forbidden, "You do not have permission to do this."));
        }

        return await next();
    }
}
