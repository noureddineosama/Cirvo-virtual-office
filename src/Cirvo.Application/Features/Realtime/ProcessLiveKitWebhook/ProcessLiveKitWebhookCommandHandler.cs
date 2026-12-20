using System.Text.Json;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Realtime;

/// <summary>Verifies LiveKit webhook signature and records the event idempotently through <see cref="IWebhookInbox"/>.</summary>
internal sealed class ProcessLiveKitWebhookCommandHandler(
    IMediaProvider mediaProvider,
    IWebhookInbox webhookInbox) : ICommandHandler<ProcessLiveKitWebhookCommand, LiveKitWebhookResultDto>
{
    public async Task<Result<LiveKitWebhookResultDto>> Handle(ProcessLiveKitWebhookCommand request, CancellationToken cancellationToken)
    {
        if (!mediaProvider.VerifyWebhookSignature(request.RawBody, request.SignatureHeader))
        {
            return Error.Unauthorized(ErrorCodes.Realtime.WebhookSignatureInvalid, "Invalid LiveKit webhook signature.");
        }

        string eventId;
        string eventType;
        try
        {
            using var doc = JsonDocument.Parse(request.RawBody);
            var root = doc.RootElement;
            eventId = root.TryGetProperty("id", out var idEl) && !string.IsNullOrWhiteSpace(idEl.GetString())
                ? idEl.GetString()!
                : Guid.CreateVersion7().ToString("N");
            eventType = root.TryGetProperty("event", out var evEl) && !string.IsNullOrWhiteSpace(evEl.GetString())
                ? evEl.GetString()!
                : "unknown";
        }
        catch (JsonException)
        {
            return Error.Validation(ErrorCodes.Validation.Failed, "Malformed LiveKit webhook payload.");
        }

        var acceptance = await webhookInbox.AcceptAsync("livekit", eventId, eventType, request.RawBody, cancellationToken);
        return new LiveKitWebhookResultDto(Accepted: true, Duplicate: acceptance == Common.Models.WebhookAcceptance.Duplicate, EventType: eventType);
    }
}
