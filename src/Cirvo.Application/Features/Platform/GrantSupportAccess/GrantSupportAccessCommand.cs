using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Platform;

public sealed record GrantSupportAccessCommand(OrganizationId OrganizationId, string Reason, int DurationMinutes = 60)
    : ICommand<SupportAccessGrantDto>, IPlatformScoped, IRequirePermission
{
    public string Permission => Permissions.PlatformSupportAccess;
}
