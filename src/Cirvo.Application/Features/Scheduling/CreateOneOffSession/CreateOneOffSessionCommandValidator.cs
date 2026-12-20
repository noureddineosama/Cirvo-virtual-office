using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

public sealed class CreateOneOffSessionCommandValidator : AbstractValidator<CreateOneOffSessionCommand>
{
    public CreateOneOffSessionCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.GraceMinutes).InclusiveBetween(0, 240).When(x => x.GraceMinutes.HasValue);
    }
}
