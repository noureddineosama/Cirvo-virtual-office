using Asp.Versioning;
using Cirvo.Api.Common;
using Cirvo.Api.Contracts.Messaging;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Messaging;
using Cirvo.Domain.Common.Identifiers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Controllers;

[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/chat")]
[Authorize]
public sealed class ChatController(ISender sender, IApiProblemFactory problems) : ApiControllerBase(sender, problems)
{
    [HttpGet("channels")]
    [ProducesResponseType<IReadOnlyList<ChannelDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListChannels(CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new ListChannelsQuery(), cancellationToken), Ok);

    [HttpPost("channels")]
    [ProducesResponseType<ChannelDto>(StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateChannel([FromBody] CreateChannelRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(
                new CreateChannelCommand(
                    request.Kind,
                    request.Name,
                    request.TeamId is { } t ? new TeamId(t) : null,
                    request.InitialMemberIds?.Select(id => new MemberId(id)).ToList()),
                cancellationToken),
            v => StatusCode(StatusCodes.Status201Created, v));

    [HttpPost("channels/{id:guid}/members")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> AddMember(Guid id, [FromBody] AddChannelMemberRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new AddChannelMemberCommand(new ChannelId(id), new MemberId(request.MemberId)), cancellationToken), NoContent);

    [HttpDelete("channels/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ArchiveChannel(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new ArchiveChannelCommand(new ChannelId(id)), cancellationToken), NoContent);

    [HttpGet("channels/{id:guid}/messages")]
    [ProducesResponseType<IReadOnlyList<MessageDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListMessages(Guid id, [FromQuery] DateTimeOffset? beforeUtc = null, [FromQuery] int limit = 50, CancellationToken cancellationToken = default) =>
        ToActionResult(await Sender.Send(new ListMessagesQuery(new ChannelId(id), beforeUtc, limit), cancellationToken), Ok);

    [HttpPost("channels/{id:guid}/messages")]
    [ProducesResponseType<MessageDto>(StatusCodes.Status201Created)]
    public async Task<IActionResult> SendMessage(Guid id, [FromBody] SendMessageRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new SendMessageCommand(new ChannelId(id), request.Body), cancellationToken),
            v => StatusCode(StatusCodes.Status201Created, v));

    [HttpPatch("channels/{id:guid}/messages/{messageId:guid}")]
    [ProducesResponseType<MessageDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> EditMessage(Guid id, Guid messageId, [FromBody] EditMessageRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new EditMessageCommand(new ChannelId(id), new MessageId(messageId), request.Body), cancellationToken), Ok);

    [HttpDelete("channels/{id:guid}/messages/{messageId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteMessage(Guid id, Guid messageId, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new DeleteMessageCommand(new ChannelId(id), new MessageId(messageId)), cancellationToken), NoContent);

    [HttpPost("channels/{id:guid}/read")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> MarkRead(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new MarkChannelReadCommand(new ChannelId(id)), cancellationToken), NoContent);
}
