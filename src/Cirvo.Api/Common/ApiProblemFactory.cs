using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Results;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Common;

/// <summary>Single place that maps error types to HTTP status codes and localizes the message for the request culture.</summary>
internal sealed class ApiProblemFactory(IErrorLocalizer localizer) : IApiProblemFactory
{
    public ProblemDetails Create(Error error, string traceIdentifier)
    {
        var problem = new ProblemDetails
        {
            Status = StatusCodeFor(error.Type),
            Title = error.Code,
            Detail = localizer.Localize(error),
        };
        problem.Extensions["code"] = error.Code;
        problem.Extensions["traceId"] = traceIdentifier;
        if (error.Details is not null)
        {
            problem.Extensions["errors"] = error.Details;
        }

        return problem;
    }

    private static int StatusCodeFor(ErrorType type) => type switch
    {
        ErrorType.Validation => StatusCodes.Status400BadRequest,
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
        ErrorType.Forbidden => StatusCodes.Status403Forbidden,
        ErrorType.TooManyRequests => StatusCodes.Status429TooManyRequests,
        _ => StatusCodes.Status500InternalServerError,
    };
}
