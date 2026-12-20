namespace Cirvo.Application.Common.Interfaces;

/// <summary>
/// Decides whether the current principal holds a permission in the current tenant.
/// Phase 1 default reads claims; Phase 3 replaces it with the DB-backed role matrix (§6.2).
/// </summary>
public interface IPermissionEvaluator
{
    ValueTask<bool> HasPermissionAsync(string permission, CancellationToken cancellationToken);
}
