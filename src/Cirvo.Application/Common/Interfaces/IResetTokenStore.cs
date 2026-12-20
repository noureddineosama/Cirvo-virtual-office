using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>Short-lived, single-use password-reset tokens issued after OTP verification.</summary>
public interface IResetTokenStore
{
    Task<string> IssueAsync(UserId userId, OtpChallengeId challengeId, TimeSpan ttl, CancellationToken cancellationToken = default);

    /// <summary>Atomically retrieves and deletes the token so it can never be consumed twice.</summary>
    Task<ResetTokenPayload?> ConsumeAsync(string token, CancellationToken cancellationToken = default);
}
