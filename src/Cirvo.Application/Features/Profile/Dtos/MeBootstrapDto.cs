namespace Cirvo.Application.Features.Profile;

public sealed record MeBootstrapDto(
    Guid UserId,
    string FullName,
    string PhoneE164,
    string? PreferredLanguage,
    MeOrganizationDto? Organization,
    string? Role,
    IReadOnlyList<string> Permissions,
    IReadOnlyDictionary<string, bool> FeatureFlags,
    DateTimeOffset ServerTimeUtc);
