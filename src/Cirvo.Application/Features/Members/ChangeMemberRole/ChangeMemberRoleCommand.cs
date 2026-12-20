using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Members;

public sealed record ChangeMemberRoleCommand(MemberId MemberId, string RoleCode)
    : ICommand, IRequirePermission
{
    public string Permission => Permissions.MembersManage;
}
