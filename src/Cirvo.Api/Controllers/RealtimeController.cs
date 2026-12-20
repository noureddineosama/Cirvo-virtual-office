using Asp.Versioning;
using Cirvo.Api.Common;
using Cirvo.Api.Contracts.Realtime;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Realtime;
using Cirvo.Domain.Common.Identifiers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Controllers;

[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/realtime")]
[Authorize]
public sealed class RealtimeController(ISender sender, IApiProblemFactory problems) : ApiControllerBase(sender, problems)
{
    [HttpPost("ticket")]
    [ProducesResponseType<RealtimeTicketDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateTicket([FromBody] CreateRealtimeTicketRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new CreateRealtimeTicketCommand(new WorkspaceId(request.WorkspaceId)), cancellationToken), Ok);

    [HttpGet("workspaces/{workspaceId:guid}/presence")]
    [ProducesResponseType<WorkspacePresenceDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetWorkspacePresence(Guid workspaceId, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new GetWorkspacePresenceQuery(new WorkspaceId(workspaceId)), cancellationToken), Ok);

    [HttpPost("media/token")]
    [ProducesResponseType<MediaTokenDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> IssueMediaToken([FromBody] IssueMediaTokenRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(
                new IssueMediaTokenCommand(
                    new RoomId(request.RoomId),
                    request.LinkAllowMicrophone,
                    request.LinkAllowCamera,
                    request.LinkAllowScreenShare),
                cancellationToken),
            Ok);

    [HttpPost("media/moderate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Moderate([FromBody] ModerateParticipantRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(
                new ModerateParticipantCommand(
                    new RoomId(request.RoomId),
                    request.TargetParticipantId,
                    request.Action,
                    request.Reason),
                cancellationToken),
            NoContent);
}
