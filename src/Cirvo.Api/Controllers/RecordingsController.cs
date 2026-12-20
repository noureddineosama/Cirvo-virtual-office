using Asp.Versioning;
using Cirvo.Api.Common;
using Cirvo.Api.Contracts.Recordings;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Recordings;
using Cirvo.Domain.Common.Identifiers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Controllers;

[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/recordings")]
[Authorize]
public sealed class RecordingsController(ISender sender, IApiProblemFactory problems) : ApiControllerBase(sender, problems)
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<RecordingDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List([FromQuery] Guid? teamId, [FromQuery] int limit = 50, CancellationToken cancellationToken = default) =>
        ToActionResult(await Sender.Send(new ListRecordingsQuery(teamId is { } t ? new TeamId(t) : null, limit), cancellationToken), Ok);

    [HttpPost("start")]
    [ProducesResponseType<RecordingDto>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Start([FromBody] StartRecordingRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(
                new StartRecordingCommand(
                    new RoomId(request.RoomId),
                    request.ScheduledSessionId is { } s ? new ScheduledSessionId(s) : null,
                    request.TeamId is { } t ? new TeamId(t) : null),
                cancellationToken),
            v => StatusCode(StatusCodes.Status201Created, v));

    [HttpPost("{id:guid}/stop")]
    [ProducesResponseType<RecordingDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Stop(Guid id, [FromBody] StopRecordingRequest? request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(
                new StopRecordingCommand(new RecordingId(id), request?.TempObjectKey, request?.SizeBytes),
                cancellationToken),
            Ok);

    [HttpPost("{id:guid}/consent")]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    public async Task<IActionResult> GiveConsent(Guid id, [FromBody] GiveRecordingConsentRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(
                new GiveRecordingConsentCommand(
                    new RecordingId(id),
                    request.NoticeVersion,
                    request.GuestIdentityId is { } g ? new GuestIdentityId(g) : null),
                cancellationToken),
            v => StatusCode(StatusCodes.Status201Created, new { id = v }));

    [HttpGet("{id:guid}/access")]
    [ProducesResponseType<RecordingAccessLinkDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAccessLink(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new GetRecordingAccessLinkQuery(new RecordingId(id)), cancellationToken), Ok);

    [HttpPost("{id:guid}/retry")]
    [ProducesResponseType<RecordingDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Retry(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new RetryRecordingUploadCommand(new RecordingId(id)), cancellationToken), Ok);

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new DeleteRecordingCommand(new RecordingId(id)), cancellationToken), NoContent);

    [HttpGet("drive")]
    [ProducesResponseType<DriveConnectionDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDriveConnection(CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new GetDriveConnectionQuery(), cancellationToken), Ok);

    [HttpPost("drive/connect")]
    [ProducesResponseType<DriveOAuthStartDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> StartDriveOAuth([FromBody] StartDriveOAuthRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new StartDriveOAuthCommand(request.RedirectUri), cancellationToken), Ok);

    [HttpPost("drive/callback")]
    [ProducesResponseType<DriveConnectionDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> CompleteDriveOAuth([FromBody] CompleteDriveOAuthRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new CompleteDriveOAuthCommand(request.Code, request.State), cancellationToken), Ok);

    [HttpPost("drive/disconnect")]
    [ProducesResponseType<DriveConnectionDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> DisconnectDrive(CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new DisconnectDriveCommand(), cancellationToken), Ok);
}
