using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

internal sealed class ListPendingGuestRequestsQueryHandler(IWorkspaceStore store)
    : IQueryHandler<ListPendingGuestRequestsQuery, IReadOnlyList<GuestJoinRequestDto>>
{
    public async Task<Result<IReadOnlyList<GuestJoinRequestDto>>> Handle(ListPendingGuestRequestsQuery request, CancellationToken cancellationToken)
    {
        var requests = await store.ListPendingGuestRequestsAsync(cancellationToken);
        return requests.Select(r => new GuestJoinRequestDto(
            r.Id.Value,
            r.LinkId.Value,
            r.GuestIdentityId.Value,
            r.RoomId?.Value,
            r.Status.ToString(),
            r.RequestedAt)).ToList();
    }
}
