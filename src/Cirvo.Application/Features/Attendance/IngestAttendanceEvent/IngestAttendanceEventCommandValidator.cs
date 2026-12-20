using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Attendance.Services;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Attendance;

public sealed class IngestAttendanceEventCommandValidator : AbstractValidator<IngestAttendanceEventCommand>
{
    public IngestAttendanceEventCommandValidator()
    {
        RuleFor(x => x.EventId.Value).NotEmpty();
        RuleFor(x => x.SessionId.Value).NotEmpty();
        RuleFor(x => x.MemberId.Value).NotEmpty();
    }
}
