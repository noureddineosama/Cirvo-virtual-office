using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Workspaces.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

internal sealed class CreateAccessLinkCommandHandler(
    IWorkspaceStore store,
    IJwtTokenService tokenService,
    IAuditTrail auditTrail,
    ICurrentUser currentUser,
    TimeProvider clock) : ICommandHandler<CreateAccessLinkCommand, CreatedAccessLinkDto>
{
    public async Task<Result<CreatedAccessLinkDto>> Handle(CreateAccessLinkCommand request, CancellationToken cancellationToken)
    {
        var org = await store.GetCurrentOrganizationAsync(cancellationToken);
        if (org is null || !org.CanCreateContent)
        {
            return Error.Forbidden(ErrorCodes.Organization.CannotCreateContent, "Organization cannot create links.");
        }

        var actor = await store.GetMemberByUserIdAsync(currentUser.UserId!.Value, cancellationToken);
        if (actor is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Actor is not a member of this organization.");
        }

        // Organization guest policy is the floor; a link can only be stricter, never looser.
        var orgPolicy = await store.GetOrganizationPolicyAsync(cancellationToken);
        var hostApproval = request.HostApprovalRequired
            || (request.Type == AccessLinkType.PublicGuest && (orgPolicy?.GuestApproval ?? GuestApprovalMode.Required) == GuestApprovalMode.Required);

        // Passwordless links are always single-use and <= 15 minutes.
        var maxUses = request.Type == AccessLinkType.PasswordlessAccess ? 1 : request.MaxUses;
        var ttlMinutes = request.Type == AccessLinkType.PasswordlessAccess
            ? Math.Min(15, request.ExpiresInMinutes)
            : request.ExpiresInMinutes;

        var now = clock.GetUtcNow();
        var expiresAt = now.AddMinutes(ttlMinutes);
        var plainToken = tokenService.GenerateOpaqueToken();
        var tokenHash = tokenService.HashSecret(plainToken);

        var link = AccessLink.Create(request.Type, tokenHash, request.WorkspaceId, request.RoomId, expiresAt, maxUses, actor.Id);
        link.Configure(hostApproval, request.AllowMicrophone, request.AllowCamera, request.AllowScreenShare, request.AllowChat, request.BoundUserId, request.BoundPhoneE164);

        store.AddAccessLink(link);
        auditTrail.Record(AuditCategory.Access, "access_link.created", "AccessLink", link.Id.Value.ToString(), reason: request.Type.ToString());
        await store.SaveChangesAsync(cancellationToken);

        return new CreatedAccessLinkDto(link.Id.Value, plainToken, link.Type.ToString(), link.ExpiresAt, link.HostApprovalRequired);
    }
}
