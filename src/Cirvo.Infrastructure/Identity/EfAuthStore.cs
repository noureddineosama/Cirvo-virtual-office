using System.Data;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Cirvo.Infrastructure.Identity;

internal sealed class EfAuthStore(AppDbContext db) : IAuthStore
{
    public Task<User?> FindUserByPhoneAsync(string phoneE164, CancellationToken cancellationToken = default) =>
        db.Set<User>().FirstOrDefaultAsync(u => u.PhoneE164 == phoneE164, cancellationToken);

    public Task<User?> FindUserByIdAsync(UserId userId, CancellationToken cancellationToken = default) =>
        db.Set<User>().FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

    public Task<bool> PhoneExistsAsync(string phoneE164, UserId? excludingUserId, CancellationToken cancellationToken = default)
    {
        var query = db.Set<User>().AsNoTracking().Where(u => u.PhoneE164 == phoneE164);
        if (excludingUserId is { } excluded)
        {
            query = query.Where(u => u.Id != excluded);
        }

        return query.AnyAsync(cancellationToken);
    }

    public async Task<ActiveMembershipInfo?> GetActiveMembershipAsync(UserId userId, CancellationToken cancellationToken = default)
    {
        var connection = db.Database.GetDbConnection();
        var shouldClose = connection.State != ConnectionState.Open;
        if (shouldClose)
        {
            await connection.OpenAsync(cancellationToken);
        }

        try
        {
            await using var cmd = connection.CreateCommand();
            cmd.CommandText = """
                SELECT tenant_id, member_id, role_id, membership_status, session_timeout_minutes
                FROM app.get_active_membership_for_user(@p_user_id)
                LIMIT 1;
                """;
            cmd.Parameters.Add(new NpgsqlParameter("p_user_id", userId.Value));

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            var tenantId = reader.GetGuid(0);
            var memberId = reader.GetGuid(1);
            var roleId = reader.GetGuid(2);
            var statusText = reader.GetString(3);
            var timeout = reader.GetInt32(4);

            var status = Enum.TryParse<MembershipStatus>(statusText, ignoreCase: true, out var parsed)
                ? parsed
                : MembershipStatus.Suspended;

            return new ActiveMembershipInfo(
                new OrganizationId(tenantId),
                new MemberId(memberId),
                new RoleId(roleId),
                status,
                timeout);
        }
        finally
        {
            if (shouldClose)
            {
                await connection.CloseAsync();
            }
        }
    }

    public Task<Organization?> FindOrganizationByIdAsync(OrganizationId organizationId, CancellationToken cancellationToken = default) =>
        db.Set<Organization>().AsNoTracking().FirstOrDefaultAsync(o => o.Id == organizationId, cancellationToken);

    public async Task<IReadOnlyList<string>> GetRolePermissionsAsync(RoleId roleId, CancellationToken cancellationToken = default) =>
        await (from rp in db.Set<RolePermission>().AsNoTracking()
               join p in db.Set<Permission>().AsNoTracking() on rp.PermissionId equals p.Id
               where rp.RoleId == roleId
               select p.Code)
            .ToListAsync(cancellationToken);

    public async Task<Device> UpsertDeviceAsync(UserId? userId, string fingerprintHash, string? label, DateTimeOffset now, CancellationToken cancellationToken = default)
    {
        var existing = await db.Set<Device>()
            .FirstOrDefaultAsync(d => d.FingerprintHash == fingerprintHash && (userId == null || d.UserId == userId || d.UserId == null), cancellationToken);

        if (existing is not null)
        {
            if (userId is { } uid)
            {
                existing.BindToUser(uid);
            }

            existing.Touch(now, label);
            return existing;
        }

        var created = Device.Seen(userId, fingerprintHash, label, now);
        db.Set<Device>().Add(created);
        return created;
    }

    public Task<int> CountRecentFailedLoginsAsync(string phoneE164, DateTimeOffset since, CancellationToken cancellationToken = default) =>
        db.Set<LoginAttempt>()
            .AsNoTracking()
            .CountAsync(a => a.PhoneE164 == phoneE164 && !a.Succeeded && a.OccurredAt >= since, cancellationToken);

    public void AddLoginAttempt(LoginAttempt attempt) => db.Set<LoginAttempt>().Add(attempt);

    public void AddSession(UserSession session) => db.Set<UserSession>().Add(session);

    public void AddRefreshToken(RefreshToken token) => db.Set<RefreshToken>().Add(token);

    public Task<RefreshToken?> FindRefreshTokenByHashAsync(string tokenHash, CancellationToken cancellationToken = default) =>
        db.Set<RefreshToken>()
            .Include(t => t.Session!)
            .ThenInclude(s => s.User)
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);

    public async Task<IReadOnlyList<RefreshToken>> GetRefreshTokensByFamilyAsync(Guid familyId, CancellationToken cancellationToken = default) =>
        await db.Set<RefreshToken>()
            .Where(t => t.FamilyId == familyId)
            .ToListAsync(cancellationToken);

    public Task<UserSession?> FindSessionByIdAsync(UserSessionId sessionId, CancellationToken cancellationToken = default) =>
        db.Set<UserSession>()
            .Include(s => s.RefreshTokens)
            .FirstOrDefaultAsync(s => s.Id == sessionId, cancellationToken);

    public async Task<IReadOnlyList<UserSession>> GetActiveSessionsForUserAsync(UserId userId, DateTimeOffset now, CancellationToken cancellationToken = default) =>
        await db.Set<UserSession>()
            .AsNoTracking()
            .Where(s => s.UserId == userId && s.RevokedAt == null && s.ExpiresAt > now)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<UserSessionId>> RevokeAllSessionsForUserAsync(
        UserId userId,
        DateTimeOffset now,
        string reason,
        UserId? revokedByUserId = null,
        OrganizationId? organizationId = null,
        CancellationToken cancellationToken = default)
    {
        var query = db.Set<UserSession>()
            .Include(s => s.RefreshTokens)
            .Where(s => s.UserId == userId && s.RevokedAt == null);

        if (organizationId is { } orgId)
        {
            query = query.Where(s => s.OrganizationId == orgId);
        }

        var sessions = await query.ToListAsync(cancellationToken);
        var ids = new List<UserSessionId>(sessions.Count);
        foreach (var session in sessions)
        {
            session.Revoke(now, reason, revokedByUserId);
            foreach (var rt in session.RefreshTokens)
            {
                rt.Revoke(now);
            }

            ids.Add(session.Id);
        }

        return ids;
    }

    public Task<OtpChallenge?> GetLatestActiveOtpAsync(string phoneE164, OtpPurpose purpose, CancellationToken cancellationToken = default) =>
        db.Set<OtpChallenge>()
            .Where(c => c.PhoneE164 == phoneE164 && c.Purpose == purpose && c.Status == OtpStatus.Issued)
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public void AddOtpChallenge(OtpChallenge challenge) => db.Set<OtpChallenge>().Add(challenge);

    public async Task<MemberUserInfo?> FindTenantMemberAsync(MemberId memberId, CancellationToken cancellationToken = default)
    {
        var member = await db.Set<OrganizationMember>()
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == memberId && m.Status != MembershipStatus.Removed, cancellationToken);

        if (member is null)
        {
            return null;
        }

        var user = await db.Set<User>()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == member.UserId, cancellationToken);

        return user is null
            ? null
            : new MemberUserInfo(member.Id, member.UserId, new OrganizationId(member.TenantId), user.PhoneE164);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
