using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

public sealed class CreateScheduleRuleCommandValidator : AbstractValidator<CreateScheduleRuleCommand>
{
    public CreateScheduleRuleCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Days).NotEqual(WeekDays.None);
        RuleFor(x => x.GraceMinutes).InclusiveBetween(0, 240).When(x => x.GraceMinutes.HasValue);
    }
}
