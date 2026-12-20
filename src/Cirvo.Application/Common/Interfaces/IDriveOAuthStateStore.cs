using Cirvo.Application.Common.Models;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>Short-lived single-use store for Google Drive OAuth PKCE + state parameters bound to org and member.</summary>
public interface IDriveOAuthStateStore
{
    Task SaveAsync(string state, DriveOAuthStatePayload payload, TimeSpan ttl, CancellationToken cancellationToken = default);

    Task<DriveOAuthStatePayload?> ConsumeAsync(string state, CancellationToken cancellationToken = default);
}
