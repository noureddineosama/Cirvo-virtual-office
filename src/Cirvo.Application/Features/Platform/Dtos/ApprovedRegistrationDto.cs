namespace Cirvo.Application.Features.Platform;

public sealed record ApprovedRegistrationDto(Guid RegistrationId, Guid OrganizationId, Guid AdminUserId, DateTimeOffset TrialEndsAt);
