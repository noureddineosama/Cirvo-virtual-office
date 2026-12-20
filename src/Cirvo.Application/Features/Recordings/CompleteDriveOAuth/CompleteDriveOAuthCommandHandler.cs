using System.Text.Json;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Recordings.Entities;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Recordings;

internal sealed class CompleteDriveOAuthCommandHandler(
    IRecordingStore store,
    IGoogleOAuthService oauthService,
    IDriveOAuthStateStore stateStore,
    IDriveTokenProtector protector,
    ITenantContext tenantContext,
    ICurrentUser currentUser,
    IAuditTrail auditTrail,
    TimeProvider clock) : ICommandHandler<CompleteDriveOAuthCommand, DriveConnectionDto>
{
    public async Task<Result<DriveConnectionDto>> Handle(CompleteDriveOAuthCommand request, CancellationToken cancellationToken)
    {
        var member = await store.GetMemberByUserIdAsync(currentUser.UserId!.Value, cancellationToken);
        if (member is null || tenantContext.TenantId is not { } tenantId)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Member not found.");
        }

        var payload = await stateStore.ConsumeAsync(request.State, cancellationToken);
        var now = clock.GetUtcNow();
        if (payload is null
            || payload.ExpiresAt <= now
            || payload.TenantId != tenantId.Value
            || payload.MemberId != member.Id.Value)
        {
            return Error.Validation(ErrorCodes.Recording.DriveOAuthInvalid, "OAuth state is invalid, expired, or does not match the current user.");
        }

        var tokens = await oauthService.ExchangeCodeAsync(request.Code, payload.CodeVerifier, payload.RedirectUri, cancellationToken);
        var encryptedRefreshToken = protector.Protect(tokens.RefreshToken);

        var org = await store.GetCurrentOrganizationAsync(cancellationToken);
        var folderPath = $"{org?.Name ?? "Cirvo"} / {now:yyyy} / {now:MM}";

        var connection = await store.GetDriveConnectionAsync(cancellationToken);
        if (connection is null)
        {
            connection = DriveConnection.NotConnected();
            store.AddDriveConnection(connection);
        }

        connection.Connect(
            tokens.AccountEmail,
            encryptedRefreshToken,
            tokens.Scopes,
            folderId: null,
            folderPath: folderPath,
            connectedBy: member.Id,
            now: now);

        auditTrail.Record(
            AuditCategory.Recording,
            "recording.drive_connected",
            "DriveConnection",
            connection.Id.Value.ToString(),
            afterJson: JsonSerializer.Serialize(new { tokens.AccountEmail, tokens.Scopes, folderPath }));

        await store.SaveChangesAsync(cancellationToken);

        return new DriveConnectionDto(
            connection.Status.ToString(),
            connection.AccountEmail,
            connection.FolderPath,
            connection.Scopes,
            connection.ConnectedAt,
            connection.LastCheckedAt,
            connection.ErrorCode);
    }
}
