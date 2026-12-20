namespace Cirvo.Application.Features.Platform;

public sealed record PlatformOrganizationDto(
    Guid Id,
    string Name,
    string Slug,
    string Status,
    string TimeZoneId,
    string Language,
    DateTimeOffset? TrialEndsAt,
    DateTimeOffset? SuspendedAt,
    string? SuspensionReason,
    DateTimeOffset CreatedAt);
