using Cirvo.Application.Common.Models;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>Atomic, single-use, short-lived ticket store for World Server WebSocket handshakes.</summary>
public interface IRealtimeTicketStore
{
    Task<string> IssueAsync(RealtimeTicketPayload payload, TimeSpan ttl, CancellationToken cancellationToken = default);

    Task<RealtimeTicketPayload?> ConsumeAsync(string ticket, CancellationToken cancellationToken = default);
}

/// <summary>LiveKit media provider boundary: scoped JWT video grants, moderation, and webhook signature verification.</summary>
public interface IMediaProvider
{
    Task<MediaTokenResult> IssueScopedTokenAsync(MediaTokenRequest request, CancellationToken cancellationToken = default);

    Task ModerateAsync(string roomName, string participantIdentity, ModerationAction action, string? reason, CancellationToken cancellationToken = default);

    bool VerifyWebhookSignature(string rawBody, string? authorizationHeader);
}
