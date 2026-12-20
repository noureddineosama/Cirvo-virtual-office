using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Platform;

public sealed class GrantSupportAccessCommandValidator : AbstractValidator<GrantSupportAccessCommand>
{
    public GrantSupportAccessCommandValidator()
    {
        RuleFor(x => x.Reason).NotEmpty().MinimumLength(5).MaximumLength(500);
        RuleFor(x => x.DurationMinutes).InclusiveBetween(5, 240);
    }
}
