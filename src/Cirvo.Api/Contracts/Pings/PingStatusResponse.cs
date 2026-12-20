namespace Cirvo.Api.Contracts.Pings;

/// <summary>Anonymous liveness answer of <c>GET /api/v1/ping</c>.</summary>
public sealed record PingStatusResponse(string Status)
{
    public static PingStatusResponse Pong { get; } = new("pong");
}
