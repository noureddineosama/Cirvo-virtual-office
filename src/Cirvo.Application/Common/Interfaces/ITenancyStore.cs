using Cirvo.Domain.Audit.Entities;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Tenancy.Entities;

namespace Cirvo.Application.Common.Interfaces;

public interface ITenancyStore
{
    Task<Organization?> GetCurrentOrganizationAsync(CancellationToken cancellationToken = default);

    Task<OrganizationPolicy?> GetOrganizationPolicyAsync(CancellationToken cancellationToken = default);

    Task<AttendancePolicy?> GetLatestAttendancePolicyAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<string, bool>> GetTenantFeatureFlagsAsync(CancellationToken cancellationToken = default);

    Task<OrganizationMember?> GetMemberByUserIdAsync(UserId userId, CancellationToken cancellationToken = default);

    Task<Role?> FindRoleByIdAsync(RoleId roleId, CancellationToken cancellationToken = default);

    Task<Role?> FindRoleByCodeAsync(string code, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Role>> ListRolesAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<(OrganizationMember Member, User User, Role Role)>> ListMembersAsync(IReadOnlySet<MemberId>? restrictToMemberIds, CancellationToken cancellationToken = default);

    Task<IReadOnlySet<MemberId>> GetMentorCohortMemberIdsAsync(MemberId mentorMemberId, CancellationToken cancellationToken = default);

    Task<OrganizationMember?> FindMemberByIdAsync(MemberId memberId, CancellationToken cancellationToken = default);

    Task<User?> FindUserByIdAsync(UserId userId, CancellationToken cancellationToken = default);

    Task<User?> FindUserByPhoneAsync(string phoneE164, CancellationToken cancellationToken = default);

    void AddUser(User user);

    void AddMember(OrganizationMember member);

    Task<bool> HasPendingInvitationForPhoneAsync(string phoneE164, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Invitation>> ListInvitationsAsync(InvitationStatus? status, CancellationToken cancellationToken = default);

    Task<Invitation?> FindInvitationByIdAsync(InvitationId invitationId, CancellationToken cancellationToken = default);

    void AddInvitationBatch(InvitationBatch batch);

    void AddInvitation(Invitation invitation);

    /// <summary>Looks up a pending invitation by SHA-256 token hash across RLS and activates user + membership atomically.</summary>
    Task<InvitationAcceptanceOutcome> AcceptInvitationByTokenHashAsync(
        string tokenHash,
        string fullName,
        string passwordHash,
        string termsVersion,
        string privacyVersion,
        string? ipAddress,
        DateTimeOffset now,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Team>> ListTeamsAsync(CancellationToken cancellationToken = default);

    Task<Team?> FindTeamByIdAsync(TeamId teamId, CancellationToken cancellationToken = default);

    void AddTeam(Team team);

    void AddTeamMember(TeamMember teamMember);

    Task<TeamMember?> FindActiveTeamMemberAsync(TeamId teamId, MemberId memberId, CancellationToken cancellationToken = default);

    Task<MentorAssignment?> GetActiveMentorAssignmentAsync(TeamId teamId, CancellationToken cancellationToken = default);

    void AddMentorAssignment(MentorAssignment assignment);

    Task<IReadOnlyList<AuditLog>> ListAuditLogsAsync(AuditCategory? category, string? action, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public sealed record InvitationAcceptanceOutcome(
    bool Succeeded,
    string? ErrorCode,
    UserId? UserId = null,
    OrganizationId? OrganizationId = null);
