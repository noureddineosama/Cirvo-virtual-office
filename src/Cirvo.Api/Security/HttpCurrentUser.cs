using System.Security.Claims;
using Cirvo.Application.Context;
using Cirvo.Domain.Identifiers;

namespace Cirvo.Api.Security;

internal sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public const string PermissionClaim = "permission";

    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public UserId? UserId =>
        Guid.TryParse(Principal?.FindFirstValue("sub") ?? Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            ? new UserId(id)
            : null;

    public IReadOnlySet<string> Permissions =>
        Principal?.FindAll(PermissionClaim).Select(c => c.Value).ToHashSet() ?? [];

    public bool HasPermission(string permission) => Permissions.Contains(permission);
}
