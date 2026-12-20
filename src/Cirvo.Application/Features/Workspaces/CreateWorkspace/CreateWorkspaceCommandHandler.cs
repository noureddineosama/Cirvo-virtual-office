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

internal sealed class CreateWorkspaceCommandHandler(
    IWorkspaceStore store,
    IEntitlementService entitlements,
    IAuditTrail auditTrail) : ICommandHandler<CreateWorkspaceCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateWorkspaceCommand request, CancellationToken cancellationToken)
    {
        var org = await store.GetCurrentOrganizationAsync(cancellationToken);
        if (org is null || !org.CanCreateContent)
        {
            return Error.Forbidden(ErrorCodes.Organization.CannotCreateContent, "Organization cannot create content.");
        }

        var quota = await entitlements.CheckQuotaAsync(UsageMeterKey.Spaces, 1m, cancellationToken);
        if (!quota.Allowed)
        {
            return Error.Forbidden(quota.ErrorCode ?? ErrorCodes.Billing.PlanLimitReached, quota.Message ?? "Plan limit reached for spaces.");
        }

        var workspace = Workspace.Create(request.Name.Trim(), request.Slug.Trim().ToLowerInvariant(), isDefault: false);
        store.AddWorkspace(workspace);
        auditTrail.Record(AuditCategory.Access, "workspace.created", "Workspace", workspace.Id.Value.ToString());
        await store.SaveChangesAsync(cancellationToken);
        await entitlements.SyncAbsoluteUsageAsync(UsageMeterKey.Spaces, quota.ProjectedUsed, cancellationToken);
        return workspace.Id.Value;
    }
}
