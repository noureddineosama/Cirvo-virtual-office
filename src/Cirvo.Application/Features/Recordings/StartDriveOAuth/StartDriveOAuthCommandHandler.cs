using System.Security.Cryptography;
using System.Text;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Recordings;

/// <summary>Starts Google Drive OAuth 2.0 Authorization Code + PKCE flow with <c>state</c> bound to tenant + member.</summary>
internal sealed class StartDriveOAuthCommandHandler(
    IRecordingStore store,
    IGoogleOAuthService oauthService,
    IDriveOAuthStateStore stateStore,
    ITenantContext tenantContext,
    ICurrentUser currentUser,
    TimeProvider clock) : ICommandHandler<StartDriveOAuthCommand, DriveOAuthStartDto>
{
    private static readonly TimeSpan StateTtl = TimeSpan.FromMinutes(10);

    public async Task<Result<DriveOAuthStartDto>> Handle(StartDriveOAuthCommand request, CancellationToken cancellationToken)
    {
        var member = await store.GetMemberByUserIdAsync(currentUser.UserId!.Value, cancellationToken);
        if (member is null || tenantContext.TenantId is not { } tenantId)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Organization admin membership is required.");
        }

        var state = Base64Url(RandomNumberGenerator.GetBytes(32));
        var codeVerifier = Base64Url(RandomNumberGenerator.GetBytes(48));
        var codeChallenge = Base64Url(SHA256.HashData(Encoding.ASCII.GetBytes(codeVerifier)));
        var expiresAt = clock.GetUtcNow().Add(StateTtl);

        await stateStore.SaveAsync(
            state,
            new DriveOAuthStatePayload(tenantId.Value, member.Id.Value, codeVerifier, request.RedirectUri, expiresAt),
            StateTtl,
            cancellationToken);

        var url = oauthService.BuildAuthorizationUrl(state, codeChallenge, request.RedirectUri);
        return new DriveOAuthStartDto(url, state, expiresAt);
    }

    private static string Base64Url(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
