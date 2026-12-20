using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>Fast active-session check (Redis-cached with DB fallback) used by JWT authentication and session revocation.</summary>
public interface ISessionValidator
{
    Task<bool> IsSessionActiveAsync(UserSessionId sessionId, CancellationToken cancellationToken = default);

    Task InvalidateSessionAsync(UserSessionId sessionId, CancellationToken cancellationToken = default);

    Task InvalidateSessionsAsync(IEnumerable<UserSessionId> sessionIds, CancellationToken cancellationToken = default);
}
