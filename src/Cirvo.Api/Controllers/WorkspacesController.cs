using Asp.Versioning;
using Cirvo.Api.Common;
using Cirvo.Api.Contracts.Common;
using Cirvo.Api.Contracts.Workspaces;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Workspaces;
using Cirvo.Domain.Common.Identifiers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/workspaces")]
public sealed class WorkspacesController(ISender sender, IApiProblemFactory problems) : ApiControllerBase(sender, problems)
{
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> List(
        [FromQuery] int limit = CursorCodec.DefaultLimit,
        [FromQuery] string? cursor = null,
        CancellationToken cancellationToken = default) =>
        ToActionResult(await Sender.Send(new ListWorkspacesQuery(limit, cursor), cancellationToken), Ok);

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateWorkspaceRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new CreateWorkspaceCommand(request.Name, request.Slug), cancellationToken),
            id => StatusCode(StatusCodes.Status201Created, new CreatedResponse(id)));

    [HttpPatch("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateWorkspaceRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new UpdateWorkspaceCommand(new WorkspaceId(id), request.Name), cancellationToken), NoContent);

    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Archive(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new ArchiveWorkspaceCommand(new WorkspaceId(id)), cancellationToken), NoContent);

    [HttpGet("{id:guid}/rooms")]
    [Authorize]
    public async Task<IActionResult> ListRooms(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new ListRoomsQuery(new WorkspaceId(id)), cancellationToken), Ok);

    [HttpPost("{id:guid}/rooms")]
    [Authorize]
    public async Task<IActionResult> CreateRoom(Guid id, [FromBody] CreateRoomRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new CreateRoomCommand(
                new WorkspaceId(id),
                request.Name,
                request.Type,
                request.Capacity,
                request.Visibility,
                request.GuestsAllowed,
                request.AllowMicrophone,
                request.AllowCamera,
                request.AllowScreenShare,
                request.RecordingAllowed), cancellationToken),
            roomId => StatusCode(StatusCodes.Status201Created, new CreatedResponse(roomId)));

    [HttpPatch("{id:guid}/rooms/{roomId:guid}")]
    [Authorize]
    public async Task<IActionResult> UpdateRoom(Guid id, Guid roomId, [FromBody] UpdateRoomRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new UpdateRoomCommand(
                new WorkspaceId(id),
                new RoomId(roomId),
                request.Name,
                request.Type,
                request.Capacity,
                request.BoundaryJson,
                request.SortOrder,
                request.Visibility,
                request.GuestsAllowed,
                request.AllowMicrophone,
                request.AllowCamera,
                request.AllowScreenShare,
                request.RecordingAllowed), cancellationToken),
            NoContent);

    [HttpDelete("{id:guid}/rooms/{roomId:guid}")]
    [Authorize]
    public async Task<IActionResult> ArchiveRoom(Guid id, Guid roomId, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new ArchiveRoomCommand(new WorkspaceId(id), new RoomId(roomId)), cancellationToken), NoContent);

    [HttpPost("{id:guid}/maps")]
    [Authorize]
    public async Task<IActionResult> CreateMapVersion(Guid id, [FromBody] CreateMapVersionRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new CreateMapVersionCommand(new WorkspaceId(id), request.GridWidth, request.GridHeight, request.DataJson), cancellationToken),
            map => StatusCode(StatusCodes.Status201Created, map));

    [HttpPost("{id:guid}/maps/{mapVersionId:guid}/publish")]
    [Authorize]
    public async Task<IActionResult> PublishMapVersion(Guid id, Guid mapVersionId, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new PublishMapVersionCommand(new WorkspaceId(id), new MapVersionId(mapVersionId)), cancellationToken), NoContent);

    [HttpPost("guest-minutes")]
    [Authorize]
    public async Task<IActionResult> RecordGuestMinutes([FromBody] RecordGuestMinutesRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new RecordGuestMinutesCommand(request.Minutes), cancellationToken), Ok);
}
