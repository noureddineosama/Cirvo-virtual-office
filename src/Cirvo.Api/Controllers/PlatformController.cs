using Asp.Versioning;
using Cirvo.Api.Common;
using Cirvo.Api.Contracts.Platform;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Platform;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/platform")]
public sealed class PlatformController(ISender sender, IApiProblemFactory problems) : ApiControllerBase(sender, problems)
{
    [HttpGet("registrations")]
    [Authorize]
    public async Task<IActionResult> ListRegistrations(
        [FromQuery] RegistrationStatus? status = null,
        [FromQuery] int limit = CursorCodec.DefaultLimit,
        [FromQuery] string? cursor = null,
        CancellationToken cancellationToken = default) =>
        ToActionResult(await Sender.Send(new ListRegistrationsQuery(status, limit, cursor), cancellationToken), Ok);

    [HttpPost("registrations/{id:guid}/approve")]
    [Authorize]
    public async Task<IActionResult> ApproveRegistration(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new ApproveRegistrationCommand(new CompanyRegistrationRequestId(id)), cancellationToken), Ok);

    [HttpPost("registrations/{id:guid}/reject")]
    [Authorize]
    public async Task<IActionResult> RejectRegistration(Guid id, [FromBody] ReasonRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new RejectRegistrationCommand(new CompanyRegistrationRequestId(id), request.Reason), cancellationToken), NoContent);

    [HttpGet("organizations")]
    [Authorize]
    public async Task<IActionResult> ListOrganizations(
        [FromQuery] OrganizationStatus? status = null,
        [FromQuery] string? search = null,
        [FromQuery] int limit = CursorCodec.DefaultLimit,
        [FromQuery] string? cursor = null,
        CancellationToken cancellationToken = default) =>
        ToActionResult(await Sender.Send(new ListPlatformOrganizationsQuery(status, search, limit, cursor), cancellationToken), Ok);

    [HttpPost("organizations/{id:guid}/suspend")]
    [Authorize]
    public async Task<IActionResult> SuspendOrganization(Guid id, [FromBody] ReasonRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new SuspendOrganizationCommand(new OrganizationId(id), request.Reason), cancellationToken), NoContent);

    [HttpPost("organizations/{id:guid}/reactivate")]
    [Authorize]
    public async Task<IActionResult> ReactivateOrganization(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new ReactivateOrganizationCommand(new OrganizationId(id)), cancellationToken), NoContent);

    [HttpGet("settings")]
    [Authorize]
    public async Task<IActionResult> ListSettings(CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new ListPlatformSettingsQuery(), cancellationToken), Ok);

    [HttpPut("settings/{key}")]
    [Authorize]
    public async Task<IActionResult> UpsertSetting(string key, [FromBody] UpsertPlatformSettingRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new UpsertPlatformSettingCommand(key, request.Value), cancellationToken), Ok);

    [HttpPost("support-access")]
    [Authorize]
    public async Task<IActionResult> GrantSupportAccess([FromBody] GrantSupportAccessRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new GrantSupportAccessCommand(new OrganizationId(request.OrganizationId), request.Reason, request.DurationMinutes), cancellationToken),
            grant => StatusCode(StatusCodes.Status201Created, grant));
}
