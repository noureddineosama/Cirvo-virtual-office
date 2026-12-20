namespace Cirvo.Api.Contracts.Pings;

/// <summary>Body of <c>POST /api/v1/pings</c>.</summary>
public sealed record RecordPingRequest(string Message);
