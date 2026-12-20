using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Platform;

internal sealed class ReactivateOrganizationCommandHandler(IPlatformStore platformStore)
    : ICommandHandler<ReactivateOrganizationCommand>
{
    public async Task<Result> Handle(ReactivateOrganizationCommand request, CancellationToken cancellationToken)
    {
        var org = await platformStore.FindOrganizationByIdAsync(request.OrganizationId, cancellationToken);
        if (org is null)
        {
            return Error.NotFound(ErrorCodes.Organization.NotFound, "Organization not found.");
        }

        org.Reactivate();
        await platformStore.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
