using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Behaviors;

internal sealed class FeatureGateBehavior<TRequest, TResponse>(IFeatureGate gate) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (request is IRequireFeature required && !await gate.IsEnabledAsync(required.Feature, cancellationToken))
        {
            return ResultFactory.Failure<TResponse>(Error.Forbidden(ErrorCodes.Feature.Disabled, $"Feature '{required.Feature}' is disabled."));
        }

        return await next();
    }
}
