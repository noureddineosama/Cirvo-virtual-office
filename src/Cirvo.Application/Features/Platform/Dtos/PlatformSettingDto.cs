namespace Cirvo.Application.Features.Platform;

public sealed record PlatformSettingDto(string Key, string Value, DateTimeOffset? UpdatedAt);
