using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Organization;

public sealed class UpdateOrganizationCommandValidator : AbstractValidator<UpdateOrganizationCommand>
{
    public UpdateOrganizationCommandValidator()
    {
        RuleFor(x => x.Name).MaximumLength(200).When(x => x.Name is not null);
        RuleFor(x => x.SessionTimeoutMinutes).InclusiveBetween(5, 1440).When(x => x.SessionTimeoutMinutes is not null);
        RuleFor(x => x.RecordingRetentionDays).InclusiveBetween(7, 3650).When(x => x.RecordingRetentionDays is not null);
    }
}
