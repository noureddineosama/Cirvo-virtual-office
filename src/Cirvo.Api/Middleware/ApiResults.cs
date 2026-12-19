using Cirvo.Domain.Results;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Middleware;

/// <summary>Maps a failed <see cref="Result"/> to RFC 9457 ProblemDetails with a stable <c>code</c> extension.</summary>
internal static class ApiResults
{
    public static IActionResult ToProblem(this ControllerBase controller, Error error)
    {
        var status = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.TooManyRequests => StatusCodes.Status429TooManyRequests,
            _ => StatusCodes.Status500InternalServerError,
        };

        var problem = new ProblemDetails { Status = status, Title = error.Code, Detail = error.Description };
        problem.Extensions["code"] = error.Code;
        problem.Extensions["traceId"] = controller.HttpContext.TraceIdentifier;
        if (error.Details is not null)
        {
            problem.Extensions["errors"] = error.Details;
        }

        return new ObjectResult(problem) { StatusCode = status };
    }

    public static IActionResult ToActionResult<T>(this ControllerBase controller, Result<T> result, Func<T, IActionResult> ok) =>
        result.IsSuccess ? ok(result.Value) : controller.ToProblem(result.Error);
}

internal sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : Microsoft.AspNetCore.Diagnostics.IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Unhandled exception");
        var problem = new ProblemDetails { Status = 500, Title = "server.error", Detail = "An unexpected error occurred." };
        problem.Extensions["code"] = "server.error";
        problem.Extensions["traceId"] = context.TraceIdentifier;
        context.Response.StatusCode = 500;
        await context.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}
