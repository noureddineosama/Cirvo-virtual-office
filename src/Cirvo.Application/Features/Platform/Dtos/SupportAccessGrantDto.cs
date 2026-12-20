namespace Cirvo.Application.Features.Platform;

public sealed record SupportAccessGrantDto(Guid GrantId, Guid OrganizationId, string Reason, DateTimeOffset StartsAt, DateTimeOffset ExpiresAt);
