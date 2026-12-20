using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Results;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Common;

/// <summary>
/// Base of every controller: dispatches through <see cref="ISender"/> and converts a <see cref="Result"/> into an HTTP response.
/// Controllers stay thin: bind the request, send one command or query, map the outcome.
/// </summary>
[ApiController]
public abstract class ApiControllerBase(ISender sender, IApiProblemFactory problems) : ControllerBase
{
    protected ISender Sender { get; } = sender;

    protected IActionResult ToProblem(Error error)
    {
        if (error.RetryAfterSeconds is { } retryAfter && retryAfter > 0)
        {
            Response.Headers.RetryAfter = retryAfter.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        var problem = problems.Create(error, HttpContext.TraceIdentifier);
        return new ObjectResult(problem) { StatusCode = problem.Status };
    }

    protected IActionResult ToActionResult(Result result, Func<IActionResult> onSuccess) =>
        result.IsSuccess ? onSuccess() : ToProblem(result.Error);

    protected IActionResult ToActionResult<T>(Result<T> result, Func<T, IActionResult> onSuccess) =>
        result.IsSuccess ? onSuccess(result.Value) : ToProblem(result.Error);
}
