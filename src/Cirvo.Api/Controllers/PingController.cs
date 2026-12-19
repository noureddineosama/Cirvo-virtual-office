using Asp.Versioning;
using Cirvo.Api.Middleware;
using Cirvo.Application.Features.Pings;
using Cirvo.Application.Messaging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/pings")]
public sealed class PingController(ISender sender) : ControllerBase
{
    public sealed record RecordPingRequest(string Message);

    [HttpGet("/api/v1/ping")]
    [AllowAnonymous]
    public IActionResult Ping() => Ok(new { status = "pong" });

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Record(RecordPingRequest request, CancellationToken ct)
    {
        var result = await sender.Send(new RecordPingCommand(request.Message), ct);
        return this.ToActionResult(result, id => CreatedAtAction(nameof(Get), new { id, version = "1" }, new { id }));
    }

    [HttpGet("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) =>
        this.ToActionResult(await sender.Send(new GetPingQuery(id), ct), Ok);
}
