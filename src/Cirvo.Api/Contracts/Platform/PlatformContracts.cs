namespace Cirvo.Api.Contracts.Platform;

public sealed record ReasonRequest(string Reason);

public sealed record UpsertPlatformSettingRequest(string Value);

public sealed record GrantSupportAccessRequest(Guid OrganizationId, string Reason, int DurationMinutes = 60);
