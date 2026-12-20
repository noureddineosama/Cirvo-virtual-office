using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Identity;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Domain.Results;
using Cirvo.Domain.Tenancy.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Cirvo.Application.Features.Members;

public sealed record BulkInviteMembersCommand(
    IReadOnlyList<string> Phones,
    string RoleCode,
    TeamId? TeamId = null,
    int ExpiresInDays = 7) : ICommand<BulkInvitationResultDto>, IRequirePermission
{
    public string Permission => Permissions.MembersManage;
}
