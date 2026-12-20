using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Infrastructure.Identity;

/// <summary>
/// Scoped holder of the signed-in user. The API's authentication middleware fills it from the validated token;
/// outside a request (jobs, message handlers) it stays unauthenticated.
/// </summary>
internal sealed class CurrentUser : ICurrentUser, ISettableCurrentUser
{
    private IReadOnlySet<string> _permissions = new HashSet<string>(StringComparer.Ordinal);

    public bool IsAuthenticated => UserId is not null;

    public UserId? UserId { get; private set; }

    public UserSessionId? SessionId { get; private set; }

    public IReadOnlySet<string> Permissions => _permissions;

    public bool HasPermission(string permission) => _permissions.Contains(permission);

    public void Set(UserId userId, IEnumerable<string> permissions, UserSessionId? sessionId = null)
    {
        ArgumentNullException.ThrowIfNull(permissions);
        UserId = userId;
        SessionId = sessionId;
        _permissions = permissions.ToHashSet(StringComparer.Ordinal);
    }

    public void Clear()
    {
        UserId = null;
        SessionId = null;
        _permissions = new HashSet<string>(StringComparer.Ordinal);
    }
}
