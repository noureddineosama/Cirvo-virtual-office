using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>Write side of <see cref="ICurrentUser"/>: only the host's authentication middleware may populate the user.</summary>
public interface ISettableCurrentUser : ICurrentUser
{
    void Set(UserId userId, IEnumerable<string> permissions, UserSessionId? sessionId = null);

    void Clear();
}
