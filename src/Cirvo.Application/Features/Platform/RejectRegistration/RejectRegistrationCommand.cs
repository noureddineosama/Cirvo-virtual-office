using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Platform;

public sealed record RejectRegistrationCommand(CompanyRegistrationRequestId RegistrationId, string Reason)
    : ICommand, IPlatformScoped, IRequirePermission
{
    public string Permission => Permissions.PlatformRegistrationsReview;
}
