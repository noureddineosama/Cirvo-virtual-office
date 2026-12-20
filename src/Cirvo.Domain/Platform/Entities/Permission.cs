using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Platform.Entities;

/// <summary>Seeded permission code such as <c>attendance.adjust</c>.</summary>
public sealed class Permission : GlobalEntity<PermissionId>
{
    private Permission()
    {
    }

    public string Code { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public static Permission Define(string code, string description) => new()
    {
        Id = PermissionId.New(),
        Code = Guard.AgainstNullOrWhiteSpace(code),
        Description = description,
    };
}
