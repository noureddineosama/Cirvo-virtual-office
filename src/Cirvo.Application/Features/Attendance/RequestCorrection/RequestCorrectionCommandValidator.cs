using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Attendance;

public sealed class RequestCorrectionCommandValidator : AbstractValidator<RequestCorrectionCommand>
{
    public RequestCorrectionCommandValidator() =>
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
}
