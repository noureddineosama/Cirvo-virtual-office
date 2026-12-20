using Asp.Versioning;
using Cirvo.Api.Common;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Notifications;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Controllers;

public sealed record UpdateNotificationPreferenceRequest(NotificationType Type, bool InApp, bool Sms, bool Email);

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/notifications")]
public sealed class NotificationsController(ISender sender, IApiProblemFactory problems) : ApiControllerBase(sender, problems)
{
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> List(
        [FromQuery] DateTimeOffset? since = null,
        [FromQuery] int limit = 50,
        CancellationToken cancellationToken = default) =>
        ToActionResult(await Sender.Send(new ListNotificationsQuery(since, limit), cancellationToken), Ok);

    [HttpPost("{id:guid}/read")]
    [Authorize]
    public async Task<IActionResult> MarkRead(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new MarkNotificationReadCommand(new NotificationId(id)), cancellationToken), NoContent);

    [HttpPost("read-all")]
    [Authorize]
    public async Task<IActionResult> MarkAllRead(CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new MarkAllNotificationsReadCommand(), cancellationToken), NoContent);

    [HttpGet("preferences")]
    [Authorize]
    public async Task<IActionResult> GetPreferences(CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new GetNotificationPreferencesQuery(), cancellationToken), Ok);

    [HttpPut("preferences")]
    [Authorize]
    public async Task<IActionResult> UpdatePreference([FromBody] UpdateNotificationPreferenceRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new UpdateNotificationPreferenceCommand(request.Type, request.InApp, request.Sms, request.Email), cancellationToken),
            NoContent);

    [HttpGet("deliveries")]
    [Authorize]
    public async Task<IActionResult> ListDeliveries([FromQuery] int limit = 50, CancellationToken cancellationToken = default) =>
        ToActionResult(await Sender.Send(new ListNotificationDeliveriesQuery(limit), cancellationToken), Ok);
}
