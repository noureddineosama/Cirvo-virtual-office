using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Platform.Entities;

/// <summary>Seeded role (OrganizationAdmin, SeniorMentor, Student, Guest, PlatformSuperAdmin).</summary>
public sealed class Role : GlobalEntity<RoleId>
{
    private Role()
    {
    }

    private readonly List<RolePermission> _rolePermissions = [];

    public IReadOnlyCollection<RolePermission> RolePermissions => _rolePermissions;

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public bool IsPlatformScope { get; private set; }

    public static Role Define(string code, string name, bool isPlatformScope) => new()
    {
        Id = RoleId.New(),
        Code = Guard.AgainstNullOrWhiteSpace(code),
        Name = Guard.AgainstNullOrWhiteSpace(name),
        IsPlatformScope = isPlatformScope,
    };
}
