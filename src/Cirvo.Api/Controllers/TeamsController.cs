using Asp.Versioning;
using Cirvo.Api.Common;
using Cirvo.Api.Contracts.Common;
using Cirvo.Api.Contracts.Teams;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Teams;
using Cirvo.Domain.Common.Identifiers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/teams")]
public sealed class TeamsController(ISender sender, IApiProblemFactory problems) : ApiControllerBase(sender, problems)
{
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> List(
        [FromQuery] int limit = CursorCodec.DefaultLimit,
        [FromQuery] string? cursor = null,
        CancellationToken cancellationToken = default) =>
        ToActionResult(await Sender.Send(new ListTeamsQuery(limit, cursor), cancellationToken), Ok);

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateTeamRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new CreateTeamCommand(request.Name, request.Description), cancellationToken),
            id => StatusCode(StatusCodes.Status201Created, new CreatedResponse(id)));

    [HttpPost("{id:guid}/members")]
    [Authorize]
    public async Task<IActionResult> AddMember(Guid id, [FromBody] AddTeamMemberRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new AddTeamMemberCommand(new TeamId(id), new MemberId(request.MemberId)), cancellationToken), NoContent);

    [HttpPut("{id:guid}/mentor")]
    [Authorize]
    public async Task<IActionResult> AssignMentor(Guid id, [FromBody] AssignTeamMentorRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new AssignTeamMentorCommand(new TeamId(id), new MemberId(request.MentorMemberId)), cancellationToken), NoContent);
}
