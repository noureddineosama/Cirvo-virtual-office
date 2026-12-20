using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Domain.Workspaces.Entities;

namespace Cirvo.Application.Common.Interfaces;

public interface IWorkspaceStore
{
    Task<Organization?> GetCurrentOrganizationAsync(CancellationToken cancellationToken = default);

    Task<OrganizationPolicy?> GetOrganizationPolicyAsync(CancellationToken cancellationToken = default);

    Task<OrganizationMember?> GetMemberByUserIdAsync(UserId userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Workspace>> ListWorkspacesAsync(CancellationToken cancellationToken = default);

    Task<Workspace?> FindWorkspaceByIdAsync(WorkspaceId id, CancellationToken cancellationToken = default);

    void AddWorkspace(Workspace workspace);

    Task<IReadOnlyList<Room>> ListRoomsAsync(WorkspaceId workspaceId, CancellationToken cancellationToken = default);

    Task<Room?> FindRoomByIdAsync(WorkspaceId workspaceId, RoomId roomId, CancellationToken cancellationToken = default);

    Task<Room?> FindRoomAsync(RoomId roomId, CancellationToken cancellationToken = default);

    void AddRoom(Room room);

    void AddRoomAccessRule(RoomAccessRule rule);

    Task<int> GetNextMapVersionNumberAsync(WorkspaceId workspaceId, CancellationToken cancellationToken = default);

    Task<MapVersion?> FindMapVersionByIdAsync(WorkspaceId workspaceId, MapVersionId mapVersionId, CancellationToken cancellationToken = default);

    void AddMapVersion(MapVersion mapVersion);

    Task<IReadOnlyList<AccessLink>> ListAccessLinksAsync(MemberId? createdByFilter, CancellationToken cancellationToken = default);

    Task<AccessLink?> FindAccessLinkByIdAsync(AccessLinkId id, CancellationToken cancellationToken = default);

    void AddAccessLink(AccessLink link);

    /// <summary>Looks up an access link by SHA-256 token hash via a narrow SECURITY DEFINER function.</summary>
    Task<ResolvedAccessLink?> LookupAccessLinkByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);

    /// <summary>Atomically increments use_count in PostgreSQL only when active and below max_uses, preventing concurrent cap bypass.</summary>
    Task<bool> TryConsumeAccessLinkAtomicallyAsync(OrganizationId organizationId, AccessLinkId linkId, DateTimeOffset now, CancellationToken cancellationToken = default);

    /// <summary>Persists guest identity, optional join request, and access-link usage inside the link's tenant transaction.</summary>
    Task<GuestRedemptionRecord> AdmitGuestThroughLinkAsync(
        ResolvedAccessLink link,
        string displayName,
        string? ipAddress,
        string? userAgent,
        DateTimeOffset now,
        CancellationToken cancellationToken = default);

    /// <summary>Records an access-link usage audit row inside the link's tenant transaction.</summary>
    Task RecordLinkUsageAsync(
        OrganizationId organizationId,
        AccessLinkId linkId,
        AccessLinkOutcome outcome,
        UserId? userId,
        string? ipAddress,
        string? userAgent,
        DateTimeOffset now,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<GuestJoinRequest>> ListPendingGuestRequestsAsync(CancellationToken cancellationToken = default);

    Task<GuestJoinRequest?> FindGuestJoinRequestByIdAsync(GuestJoinRequestId id, CancellationToken cancellationToken = default);

    Task<long> AddGuestMinutesAsync(DateOnly periodMonth, long minutes, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public sealed record ResolvedAccessLink(
    OrganizationId OrganizationId,
    AccessLinkId LinkId,
    AccessLinkType Type,
    WorkspaceId? WorkspaceId,
    RoomId? RoomId,
    DateTimeOffset ExpiresAt,
    int? MaxUses,
    int UseCount,
    bool HostApprovalRequired,
    bool AllowMicrophone,
    bool AllowCamera,
    bool AllowScreenShare,
    bool AllowChat,
    UserId? BoundUserId,
    DateTimeOffset? UsedAt,
    DateTimeOffset? RevokedAt);

public sealed record GuestRedemptionRecord(
    GuestIdentityId GuestIdentityId,
    GuestJoinRequestId? JoinRequestId,
    bool AwaitingApproval,
    DateTimeOffset ExpiresAt);
