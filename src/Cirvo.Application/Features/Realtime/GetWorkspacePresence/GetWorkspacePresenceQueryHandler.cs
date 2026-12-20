using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Realtime;

/// <summary>Reads live workspace presence from Redis ("N inside", live list). Presence is never written to attendance.</summary>
internal sealed class GetWorkspacePresenceQueryHandler(
    IPresenceStore presenceStore,
    ITenantContext tenantContext) : IQueryHandler<GetWorkspacePresenceQuery, WorkspacePresenceDto>
{
    private static readonly TimeSpan StaleAfter = TimeSpan.FromMinutes(2);

    public async Task<Result<WorkspacePresenceDto>> Handle(GetWorkspacePresenceQuery request, CancellationToken cancellationToken)
    {
        if (tenantContext.TenantId is not { } tenantId)
        {
            return Error.Forbidden(ErrorCodes.Tenant.NotResolved, "Tenant is not resolved.");
        }

        var entries = await presenceStore.ListAsync(tenantId, request.WorkspaceId.Value, StaleAfter, cancellationToken);
        var participants = entries
            .Select(e => new WorkspacePresenceParticipantDto(e.UserId, e.State.ToString(), e.UpdatedAt))
            .ToList();

        return new WorkspacePresenceDto(request.WorkspaceId.Value, participants.Count, participants);
    }
}
