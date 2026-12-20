using Asp.Versioning;
using Cirvo.Api.Common;
using Cirvo.Api.Contracts.Workspaces;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Workspaces;
using Cirvo.Domain.Common.Identifiers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/access-links")]
public sealed class AccessLinksController(ISender sender, IApiProblemFactory problems) : ApiControllerBase(sender, problems)
{
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateAccessLinkRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new CreateAccessLinkCommand(
                request.Type,
                request.WorkspaceId is { } wid ? new WorkspaceId(wid) : null,
                request.RoomId is { } rid ? new RoomId(rid) : null,
                request.ExpiresInMinutes,
                request.MaxUses,
                request.HostApprovalRequired,
                request.AllowMicrophone,
                request.AllowCamera,
                request.AllowScreenShare,
                request.AllowChat,
                request.BoundUserId is { } uid ? new UserId(uid) : null,
                request.BoundPhoneE164), cancellationToken),
            link => StatusCode(StatusCodes.Status201Created, link));

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> List(
        [FromQuery] int limit = CursorCodec.DefaultLimit,
        [FromQuery] string? cursor = null,
        CancellationToken cancellationToken = default) =>
        ToActionResult(await Sender.Send(new ListAccessLinksQuery(limit, cursor), cancellationToken), Ok);

    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Revoke(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new RevokeAccessLinkCommand(new AccessLinkId(id)), cancellationToken), NoContent);

    [HttpGet("status")]
    [AllowAnonymous]
    public async Task<IActionResult> Status([FromQuery] string token, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new GetAccessLinkStatusQuery(token), cancellationToken), Ok);

    [HttpPost("redeem")]
    [AllowAnonymous]
    public async Task<IActionResult> Redeem([FromBody] RedeemAccessLinkRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new RedeemAccessLinkCommand(request.Token, request.GuestDisplayName), cancellationToken), Ok);

    [HttpGet("guest-requests")]
    [Authorize]
    public async Task<IActionResult> ListGuestRequests(CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new ListPendingGuestRequestsQuery(), cancellationToken), Ok);

    [HttpPost("guest-requests/{id:guid}/approve")]
    [Authorize]
    public async Task<IActionResult> ApproveGuest(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new DecideGuestJoinRequestCommand(new GuestJoinRequestId(id), Approve: true), cancellationToken), NoContent);

    [HttpPost("guest-requests/{id:guid}/deny")]
    [Authorize]
    public async Task<IActionResult> DenyGuest(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new DecideGuestJoinRequestCommand(new GuestJoinRequestId(id), Approve: false), cancellationToken), NoContent);
}
