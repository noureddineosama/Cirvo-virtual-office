using System.Text;
using Asp.Versioning;
using Cirvo.Api.Common;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Realtime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Controllers;

[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/webhooks")]
public sealed class WebhooksController(ISender sender, IApiProblemFactory problems) : ApiControllerBase(sender, problems)
{
    [HttpPost("livekit")]
    [AllowAnonymous]
    [ProducesResponseType<LiveKitWebhookResultDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> LiveKit(CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(Request.Body, Encoding.UTF8);
        var rawBody = await reader.ReadToEndAsync(cancellationToken);
        var signature = Request.Headers.Authorization.FirstOrDefault()
            ?? Request.Headers["X-LiveKit-Signature"].FirstOrDefault();

        return ToActionResult(await Sender.Send(new ProcessLiveKitWebhookCommand(rawBody, signature), cancellationToken), Ok);
    }
}
