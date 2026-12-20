using Asp.Versioning;
using Cirvo.Api.Common;
using Cirvo.Api.Contracts.Members;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Members;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/members")]
public sealed class MembersController(ISender sender, IApiProblemFactory problems) : ApiControllerBase(sender, problems)
{
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> List(
        [FromQuery] int limit = CursorCodec.DefaultLimit,
        [FromQuery] string? cursor = null,
        CancellationToken cancellationToken = default) =>
        ToActionResult(await Sender.Send(new ListMembersQuery(limit, cursor), cancellationToken), Ok);

    [HttpPatch("{id:guid}/role")]
    [Authorize]
    public async Task<IActionResult> ChangeRole(Guid id, [FromBody] ChangeMemberRoleRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(request.ToCommand(id), cancellationToken), NoContent);

    [HttpPost("{id:guid}/suspend")]
    [Authorize]
    public async Task<IActionResult> Suspend(Guid id, [FromBody] SuspendMemberRequest? request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(request.ToCommand(id), cancellationToken), NoContent);

    [HttpPost("{id:guid}/reactivate")]
    [Authorize]
    public async Task<IActionResult> Reactivate(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new ReactivateMemberCommand(new MemberId(id)), cancellationToken), NoContent);

    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Remove(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new RemoveMemberCommand(new MemberId(id)), cancellationToken), NoContent);

    [HttpPost("{id:guid}/revoke-sessions")]
    [Authorize]
    public async Task<IActionResult> RevokeSessions(Guid id, [FromBody] RevokeMemberSessionsRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(request.ToCommand(id), cancellationToken), NoContent);

    [HttpPost("{id:guid}/phone/change")]
    [Authorize]
    public async Task<IActionResult> ChangePhone(Guid id, [FromBody] AdminChangeMemberPhoneRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(request.ToCommand(id), cancellationToken), NoContent);

    [HttpPost("invitations/bulk")]
    [Authorize]
    public async Task<IActionResult> BulkInvite([FromBody] BulkInviteMembersRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(request.ToCommand(), cancellationToken), Ok);

    [HttpGet("invitations")]
    [Authorize]
    public async Task<IActionResult> ListInvitations(
        [FromQuery] InvitationStatus? status = null,
        [FromQuery] int limit = CursorCodec.DefaultLimit,
        [FromQuery] string? cursor = null,
        CancellationToken cancellationToken = default) =>
        ToActionResult(await Sender.Send(new ListInvitationsQuery(status, limit, cursor), cancellationToken), Ok);

    [HttpPost("invitations/{id:guid}/resend")]
    [Authorize]
    public async Task<IActionResult> ResendInvitation(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new ResendInvitationCommand(new InvitationId(id)), cancellationToken), NoContent);

    [HttpDelete("invitations/{id:guid}")]
    [Authorize]
    public async Task<IActionResult> RevokeInvitation(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new RevokeInvitationCommand(new InvitationId(id)), cancellationToken), NoContent);

    [HttpPost("invitations/accept")]
    [AllowAnonymous]
    public async Task<IActionResult> AcceptInvitation([FromBody] AcceptInvitationRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(request.ToCommand(), cancellationToken), Ok);
}
