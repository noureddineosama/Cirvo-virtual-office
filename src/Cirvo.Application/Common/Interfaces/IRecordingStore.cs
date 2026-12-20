using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Recordings.Entities;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Domain.Workspaces.Entities;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>Persistence abstraction for Phase 9 Recordings and Google Drive connections.</summary>
public interface IRecordingStore
{
    Task<Organization?> GetCurrentOrganizationAsync(CancellationToken cancellationToken = default);

    Task<OrganizationPolicy?> GetOrganizationPolicyAsync(CancellationToken cancellationToken = default);

    Task<OrganizationMember?> GetMemberByUserIdAsync(UserId userId, CancellationToken cancellationToken = default);

    Task<string?> GetMemberRoleCodeAsync(OrganizationMember member, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserId>> ListOrgAdminUserIdsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlySet<TeamId>> GetMemberTeamIdsAsync(MemberId memberId, CancellationToken cancellationToken = default);

    Task<IReadOnlySet<TeamId>> GetMentorTeamIdsAsync(MemberId mentorMemberId, CancellationToken cancellationToken = default);

    Task<(Room? Room, RoomAccessRule? Rule)> FindRoomWithRuleAsync(RoomId roomId, CancellationToken cancellationToken = default);

    Task<DriveConnection?> GetDriveConnectionAsync(CancellationToken cancellationToken = default);

    Task<Recording?> FindRecordingByIdAsync(RecordingId id, CancellationToken cancellationToken = default);

    Task<Recording?> FindRecordingByEgressIdAsync(string egressId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Recording>> ListRecordingsAsync(
        TeamId? teamId,
        int limit,
        CancellationToken cancellationToken = default);

    void AddRecording(Recording recording);

    void AddDriveConnection(DriveConnection connection);

    void AddConsent(RecordingConsent consent);

    void AddAccessLog(RecordingAccessLog log);

    void AddUploadAttempt(UploadAttempt attempt);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
