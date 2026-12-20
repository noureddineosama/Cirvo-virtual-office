using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Recordings.Entities;

/// <summary>The organization's own Google Drive (per-organization ownership). Refresh token is encrypted at rest.</summary>
public sealed class DriveConnection : TenantAggregate<DriveConnectionId>
{
    private DriveConnection()
    {
    }

    public DriveConnectionStatus Status { get; private set; }

    public string? AccountEmail { get; private set; }

    public string? FolderId { get; private set; }

    public string? FolderPath { get; private set; }

    public string? RefreshTokenEncrypted { get; private set; }

    public string? Scopes { get; private set; }

    public MemberId? ConnectedByMemberId { get; private set; }

    public DateTimeOffset? ConnectedAt { get; private set; }

    public DateTimeOffset? LastCheckedAt { get; private set; }

    public string? ErrorCode { get; private set; }

    public static DriveConnection NotConnected() => new() { Id = DriveConnectionId.New(), Status = DriveConnectionStatus.NotConnected };
}
