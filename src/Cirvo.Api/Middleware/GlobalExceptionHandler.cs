using Cirvo.Api.Common;
using Cirvo.Domain.Results;
using Microsoft.AspNetCore.Diagnostics;

namespace Cirvo.Api.Middleware;

/// <summary>Last line of defence: logs the exception and answers a localized 500 problem without leaking details.</summary>
internal sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IApiProblemFactory problems) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Unhandled exception");

        var problem = problems.Create(Error.Failure(ErrorCodes.Server.Error, "An unexpected error occurred."), context.TraceIdentifier);
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}
