using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Platform;

public sealed record ApproveRegistrationCommand(CompanyRegistrationRequestId RegistrationId)
    : ICommand<ApprovedRegistrationDto>, IPlatformScoped, IRequirePermission, INonTransactional
{
    public string Permission => Permissions.PlatformRegistrationsReview;
}
