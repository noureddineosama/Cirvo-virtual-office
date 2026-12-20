using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Platform.Entities;

/// <summary>Join row between roles and permissions (composite key role_id + permission_id).</summary>
public sealed class RolePermission
{
    private RolePermission()
    {
    }

    public Role? Role { get; private set; }

    public Permission? Permission { get; private set; }

    public RoleId RoleId { get; private set; }

    public PermissionId PermissionId { get; private set; }

    public static RolePermission Grant(RoleId roleId, PermissionId permissionId) => new() { RoleId = roleId, PermissionId = permissionId };
}
