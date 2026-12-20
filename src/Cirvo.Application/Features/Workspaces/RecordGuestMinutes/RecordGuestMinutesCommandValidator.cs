using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

public sealed class RecordGuestMinutesCommandValidator : AbstractValidator<RecordGuestMinutesCommand>
{
    public RecordGuestMinutesCommandValidator() => RuleFor(x => x.Minutes).InclusiveBetween(1, 10_000);
}
