using Cirvo.Application.Common.Constants;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Cirvo.Infrastructure.Repositories;

/// <summary>Idempotently seeds the 5 system roles, all Section 4 permissions, and default platform settings.</summary>
public sealed class RbacSeeder(AppDbContext db)
{
    public async Task EnsureSeededAsync(CancellationToken cancellationToken = default)
    {
        var existingRoles = await db.Set<Role>().ToDictionaryAsync(r => r.Code, StringComparer.Ordinal, cancellationToken);
        var existingPerms = await db.Set<Permission>().ToDictionaryAsync(p => p.Code, StringComparer.Ordinal, cancellationToken);
        var existingLinks = await db.Set<RolePermission>().ToListAsync(cancellationToken);
        var linkSet = existingLinks.Select(l => (l.RoleId, l.PermissionId)).ToHashSet();

        foreach (var (roleCode, permCodes) in Permissions.RoleMatrix)
        {
            if (!existingRoles.TryGetValue(roleCode, out var role))
            {
                role = Role.Define(roleCode, roleCode, isPlatformScope: roleCode == "PlatformSuperAdmin");
                db.Set<Role>().Add(role);
                existingRoles[roleCode] = role;
            }

            foreach (var permCode in permCodes)
            {
                if (!existingPerms.TryGetValue(permCode, out var perm))
                {
                    perm = Permission.Define(permCode, permCode);
                    db.Set<Permission>().Add(perm);
                    existingPerms[permCode] = perm;
                }

                if (linkSet.Add((role.Id, perm.Id)))
                {
                    db.Set<RolePermission>().Add(RolePermission.Grant(role.Id, perm.Id));
                }
            }
        }

        await EnsureSettingAsync("recording_retention_days", "90", cancellationToken);
        await EnsureSettingAsync("default_session_timeout_minutes", "30", cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureSettingAsync(string key, string defaultValue, CancellationToken cancellationToken)
    {
        if (!await db.Set<PlatformSetting>().AnyAsync(s => s.Key == key, cancellationToken))
        {
            db.Set<PlatformSetting>().Add(PlatformSetting.Set(key, defaultValue));
        }
    }
}
