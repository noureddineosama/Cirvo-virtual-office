using Asp.Versioning;
using Cirvo.Api.Common;
using Cirvo.Api.Contracts.Common;
using Cirvo.Api.Contracts.Pings;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Pings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/pings")]
public sealed class PingsController(ISender sender, IApiProblemFactory problems) : ApiControllerBase(sender, problems)
{
    [HttpGet("/api/v{version:apiVersion}/ping")]
    [AllowAnonymous]
    public IActionResult Ping() => Ok(PingStatusResponse.Pong);

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Record(RecordPingRequest request, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(new RecordPingCommand(request.Message), cancellationToken);
        return ToActionResult(result, id => CreatedAtAction(nameof(Get), new { id, version = "1" }, new CreatedResponse(id)));
    }

    [HttpGet("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new GetPingQuery(id), cancellationToken), Ok);
}
