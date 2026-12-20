using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Platform;

internal sealed class SuspendOrganizationCommandHandler(IPlatformStore platformStore, TimeProvider clock)
    : ICommandHandler<SuspendOrganizationCommand>
{
    public async Task<Result> Handle(SuspendOrganizationCommand request, CancellationToken cancellationToken)
    {
        var org = await platformStore.FindOrganizationByIdAsync(request.OrganizationId, cancellationToken);
        if (org is null)
        {
            return Error.NotFound(ErrorCodes.Organization.NotFound, "Organization not found.");
        }

        org.Suspend(request.Reason.Trim(), clock.GetUtcNow());
        await platformStore.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
