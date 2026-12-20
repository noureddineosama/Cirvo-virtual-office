using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Platform.Entities;

/// <summary>Global settings edited in the super-admin console (default language, recording retention days, session timeout).</summary>
public sealed class PlatformSetting : GlobalEntity<PlatformSettingId>
{
    private PlatformSetting()
    {
    }

    public string Key { get; private set; } = string.Empty;

    public string Value { get; private set; } = string.Empty;

    public static PlatformSetting Set(string key, string value) => new()
    {
        Id = PlatformSettingId.New(),
        Key = Guard.AgainstNullOrWhiteSpace(key),
        Value = value,
    };

    public void Update(string value) => Value = value;
}
