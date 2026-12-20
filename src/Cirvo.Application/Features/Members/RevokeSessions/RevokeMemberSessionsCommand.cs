using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Features.Members;

public sealed record RevokeMemberSessionsCommand(MemberId MemberId, string Reason)
    : ICommand, IRequirePermission
{
    public string Permission => Permissions.MembersRevokeSessions;
}
