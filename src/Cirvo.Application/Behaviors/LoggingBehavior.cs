using System.Diagnostics;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Results;
using Microsoft.Extensions.Logging;

namespace Cirvo.Application.Behaviors;

/// <summary>Logs request name, outcome and duration. Never logs the payload (PII, SRS §12).</summary>
internal sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var name = typeof(TRequest).Name;
        var started = Stopwatch.GetTimestamp();
        var response = await next();
        var elapsed = Stopwatch.GetElapsedTime(started);

        if (response.IsSuccess)
        {
            logger.LogInformation("Handled {Request} in {ElapsedMs} ms", name, elapsed.TotalMilliseconds);
        }
        else
        {
            logger.LogWarning(
                "Handled {Request} with error {ErrorCode} ({ErrorType}) in {ElapsedMs} ms",
                name, response.Error.Code, response.Error.Type, elapsed.TotalMilliseconds);
        }

        return response;
    }
}
