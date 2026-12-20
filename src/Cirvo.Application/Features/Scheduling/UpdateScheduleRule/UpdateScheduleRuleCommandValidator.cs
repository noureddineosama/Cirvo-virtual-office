using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

public sealed class UpdateScheduleRuleCommandValidator : AbstractValidator<UpdateScheduleRuleCommand>
{
    public UpdateScheduleRuleCommandValidator()
    {
        RuleFor(x => x.Days).NotEqual(WeekDays.None);
        RuleFor(x => x.TimeZoneId).NotEmpty().MaximumLength(100);
        RuleFor(x => x.GraceMinutes).InclusiveBetween(0, 240);
    }
}
