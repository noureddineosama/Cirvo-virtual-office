using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

public sealed record DecideGuestJoinRequestCommand(GuestJoinRequestId RequestId, bool Approve)
    : ICommand, IRequirePermission
{
    public string Permission => Permissions.GuestsApprove;
}
