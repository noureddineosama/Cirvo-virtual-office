using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Common.Interfaces;

public interface IPresenceStore
{
    Task SetAsync(TenantId tenant, Guid workspaceId, Guid userId, PresenceState state, CancellationToken cancellationToken = default);

    Task RemoveAsync(TenantId tenant, Guid workspaceId, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Entries not refreshed within <paramref name="staleAfter"/> are ignored (a crashed client never lingers).</summary>
    Task<IReadOnlyList<PresenceEntry>> ListAsync(TenantId tenant, Guid workspaceId, TimeSpan staleAfter, CancellationToken cancellationToken = default);
}
