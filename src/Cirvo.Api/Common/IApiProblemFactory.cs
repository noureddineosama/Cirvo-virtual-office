using Cirvo.Domain.Results;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Common;

/// <summary>Turns a domain <see cref="Error"/> into an RFC 9457 problem response with a stable <c>code</c> extension.</summary>
public interface IApiProblemFactory
{
    ProblemDetails Create(Error error, string traceIdentifier);
}
