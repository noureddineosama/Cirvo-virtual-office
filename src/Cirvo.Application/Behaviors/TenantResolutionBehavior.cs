using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Behaviors;

/// <summary>Fails closed: tenant-scoped requests cannot run without a resolved tenant (SRS §11).</summary>
internal sealed class TenantResolutionBehavior<TRequest, TResponse>(ITenantContext tenantContext)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (request is IPlatformScoped or IAllowAnonymous || tenantContext.IsResolved)
        {
            return next();
        }

        return Task.FromResult(ResultFactory.Failure<TResponse>(
            Error.Forbidden(ErrorCodes.Tenant.NotResolved, "No organization context was resolved for this request.")));
    }
}
