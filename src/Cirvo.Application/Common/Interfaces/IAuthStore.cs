using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Domain.Tenancy.Entities;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>
/// Dedicated persistence boundary for Identity entities (<see cref="UserSession"/>, <see cref="RefreshToken"/>,
/// <see cref="OtpChallenge"/>, <see cref="LoginAttempt"/>, <see cref="Device"/>) and the narrow RLS-safe membership
/// lookup needed during anonymous authentication.
/// </summary>
public interface IAuthStore
{
    Task<User?> FindUserByPhoneAsync(string phoneE164, CancellationToken cancellationToken = default);

    Task<User?> FindUserByIdAsync(UserId userId, CancellationToken cancellationToken = default);

    Task<bool> PhoneExistsAsync(string phoneE164, UserId? excludingUserId, CancellationToken cancellationToken = default);

    /// <summary>Looks up a user's single active organization membership via a narrow SECURITY DEFINER database function.</summary>
    Task<ActiveMembershipInfo?> GetActiveMembershipAsync(UserId userId, CancellationToken cancellationToken = default);

    Task<Organization?> FindOrganizationByIdAsync(OrganizationId organizationId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetRolePermissionsAsync(RoleId roleId, CancellationToken cancellationToken = default);

    Task<Device> UpsertDeviceAsync(UserId? userId, string fingerprintHash, string? label, DateTimeOffset now, CancellationToken cancellationToken = default);

    Task<int> CountRecentFailedLoginsAsync(string phoneE164, DateTimeOffset since, CancellationToken cancellationToken = default);

    void AddLoginAttempt(LoginAttempt attempt);

    void AddSession(UserSession session);

    void AddRefreshToken(RefreshToken token);

    Task<RefreshToken?> FindRefreshTokenByHashAsync(string tokenHash, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RefreshToken>> GetRefreshTokensByFamilyAsync(Guid familyId, CancellationToken cancellationToken = default);

    Task<UserSession?> FindSessionByIdAsync(UserSessionId sessionId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserSession>> GetActiveSessionsForUserAsync(UserId userId, DateTimeOffset now, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserSessionId>> RevokeAllSessionsForUserAsync(
        UserId userId,
        DateTimeOffset now,
        string reason,
        UserId? revokedByUserId = null,
        OrganizationId? organizationId = null,
        CancellationToken cancellationToken = default);

    Task<OtpChallenge?> GetLatestActiveOtpAsync(string phoneE164, OtpPurpose purpose, CancellationToken cancellationToken = default);

    void AddOtpChallenge(OtpChallenge challenge);

    /// <summary>Finds a member inside the current tenant's RLS scope (returns null if missing or in another tenant).</summary>
    Task<MemberUserInfo?> FindTenantMemberAsync(MemberId memberId, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
