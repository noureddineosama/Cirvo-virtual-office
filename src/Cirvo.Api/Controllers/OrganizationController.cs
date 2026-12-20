using Asp.Versioning;
using Cirvo.Api.Common;
using Cirvo.Api.Contracts.Organization;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Organization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/organization")]
public sealed class OrganizationController(ISender sender, IApiProblemFactory problems) : ApiControllerBase(sender, problems)
{
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Get(CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new GetOrganizationQuery(), cancellationToken), Ok);

    [HttpPatch]
    [Authorize]
    public async Task<IActionResult> Update([FromBody] UpdateOrganizationRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new UpdateOrganizationCommand(
                request.Name,
                request.TimeZoneId,
                request.Language,
                request.WeekStartsOn,
                request.GuestApproval,
                request.RecordingsAllowed,
                request.MentorsMayRecord,
                request.SessionTimeoutMinutes,
                request.RecordingRetentionDays), cancellationToken),
            Ok);
}
