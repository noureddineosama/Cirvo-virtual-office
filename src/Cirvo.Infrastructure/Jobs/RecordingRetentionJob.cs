using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Recordings.Entities;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cirvo.Infrastructure.Jobs;

/// <summary>
/// Enforces per-organization recording retention (default 90 days) by deleting Drive files and temp files,
/// plus cleans up failed temp files older than 7 days (ADR-005).
/// </summary>
public sealed class RecordingRetentionJob(
    AppDbContext db,
    ITenantContextAccessor tenantAccessor,
    ITempRecordingStorage tempStorage,
    IGoogleOAuthService oauthService,
    IGoogleDriveClient driveClient,
    IDriveTokenProtector protector,
    TimeProvider clock,
    ILogger<RecordingRetentionJob> logger)
{
    public async Task<int> RunAsync(CancellationToken cancellationToken = default)
    {
        var now = clock.GetUtcNow();
        var orgs = await db.Set<Organization>().ToListAsync(cancellationToken);
        var purged = 0;

        foreach (var org in orgs)
        {
            tenantAccessor.Set(new TenantId(org.Id.Value));
            var policy = await db.Set<OrganizationPolicy>().FirstOrDefaultAsync(cancellationToken);
            var retentionDays = policy?.RecordingRetentionDays ?? 90;

            var drive = await db.Set<DriveConnection>().FirstOrDefaultAsync(cancellationToken);
            string? accessToken = null;
            if (drive is { IsUsable: true })
            {
                try
                {
                    var refresh = protector.Unprotect(drive.RefreshTokenEncrypted!);
                    accessToken = await oauthService.RefreshAccessTokenAsync(refresh, cancellationToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.LogWarning(ex, "Could not refresh Drive token during retention for org {OrgId}", org.Id.Value);
                }
            }

            var recordings = await db.Set<Recording>()
                .Where(r => r.Status != RecordingStatus.Deleted)
                .ToListAsync(cancellationToken);

            foreach (var rec in recordings)
            {
                if (rec.IsRetentionExpired(now, retentionDays))
                {
                    if (!string.IsNullOrWhiteSpace(rec.TempObjectKey))
                    {
                        await tempStorage.DeleteAsync(rec.TempObjectKey, cancellationToken);
                    }

                    if (accessToken is not null && !string.IsNullOrWhiteSpace(rec.DriveFileId))
                    {
                        try
                        {
                            await driveClient.DeleteFileAsync(accessToken, rec.DriveFileId, cancellationToken);
                        }
                        catch (Exception ex) when (ex is not OperationCanceledException)
                        {
                            logger.LogWarning(ex, "Drive file deletion failed for expired recording {RecordingId}", rec.Id.Value);
                        }
                    }

                    rec.MarkDeleted(now);
                    purged++;
                }
                else if (rec.Status == RecordingStatus.Failed
                    && !string.IsNullOrWhiteSpace(rec.TempObjectKey)
                    && now >= rec.StartedAt.AddDays(7))
                {
                    await tempStorage.DeleteAsync(rec.TempObjectKey, cancellationToken);
                    rec.ClearTempObjectKey();
                }
            }

            if (db.ChangeTracker.HasChanges())
            {
                await db.SaveChangesAsync(cancellationToken);
            }
        }

        return purged;
    }
}
