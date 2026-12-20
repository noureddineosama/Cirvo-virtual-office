using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Infrastructure.Identity;

/// <summary>Phase 1 default: permissions come from the caller's token claims. Replaced by the DB-backed role matrix later.</summary>
internal sealed class ClaimsPermissionEvaluator(ICurrentUser currentUser) : IPermissionEvaluator
{
    public ValueTask<bool> HasPermissionAsync(string permission, CancellationToken cancellationToken) =>
        ValueTask.FromResult(currentUser.HasPermission(permission));
}
