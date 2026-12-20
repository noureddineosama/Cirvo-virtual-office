using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Organization;

public sealed record GetOrganizationQuery : IQuery<OrganizationDetailsDto>, IRequirePermission
{
    public string Permission => Permissions.OrganizationManage;
}
