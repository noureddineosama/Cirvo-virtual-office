using Asp.Versioning;
using Cirvo.Api.Common;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Profile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/me")]
public sealed class MeController(ISender sender, IApiProblemFactory problems) : ApiControllerBase(sender, problems)
{
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(MeBootstrapDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new GetMeQuery(), cancellationToken), Ok);
}
