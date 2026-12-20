using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Common.Interfaces;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    UserId? UserId { get; }

    UserSessionId? SessionId { get; }

    /// <summary>Permission claims resolved for the current request (never baked into long-lived tokens).</summary>
    IReadOnlySet<string> Permissions { get; }

    bool HasPermission(string permission);
}
