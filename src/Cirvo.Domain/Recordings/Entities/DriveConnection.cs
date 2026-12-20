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

    public bool IsUsable => Status == DriveConnectionStatus.Connected && !string.IsNullOrWhiteSpace(RefreshTokenEncrypted);

    public void Connect(
        string accountEmail,
        string refreshTokenEncrypted,
        string scopes,
        string? folderId,
        string? folderPath,
        MemberId connectedBy,
        DateTimeOffset now)
    {
        Status = DriveConnectionStatus.Connected;
        AccountEmail = Guard.AgainstNullOrWhiteSpace(accountEmail, nameof(accountEmail));
        RefreshTokenEncrypted = Guard.AgainstNullOrWhiteSpace(refreshTokenEncrypted, nameof(refreshTokenEncrypted));
        Scopes = Guard.AgainstNullOrWhiteSpace(scopes, nameof(scopes));
        FolderId = folderId;
        FolderPath = folderPath;
        ConnectedByMemberId = connectedBy;
        ConnectedAt = now;
        LastCheckedAt = now;
        ErrorCode = null;
    }

    public void UpdateFolder(string folderId, string folderPath)
    {
        FolderId = Guard.AgainstNullOrWhiteSpace(folderId, nameof(folderId));
        FolderPath = Guard.AgainstNullOrWhiteSpace(folderPath, nameof(folderPath));
    }

    public void MarkExpired(string errorCode, DateTimeOffset now)
    {
        Status = DriveConnectionStatus.Expired;
        ErrorCode = errorCode;
        LastCheckedAt = now;
    }

    public void MarkError(string errorCode, DateTimeOffset now)
    {
        Status = DriveConnectionStatus.Error;
        ErrorCode = errorCode;
        LastCheckedAt = now;
    }

    public void Disconnect(DateTimeOffset now)
    {
        Status = DriveConnectionStatus.Disconnected;
        RefreshTokenEncrypted = null;
        ErrorCode = null;
        LastCheckedAt = now;
    }

    public void TouchChecked(DateTimeOffset now) => LastCheckedAt = now;
}
