using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

public sealed record ListPendingGuestRequestsQuery : IQuery<IReadOnlyList<GuestJoinRequestDto>>, IRequirePermission
{
    public string Permission => Permissions.GuestsApprove;
}
