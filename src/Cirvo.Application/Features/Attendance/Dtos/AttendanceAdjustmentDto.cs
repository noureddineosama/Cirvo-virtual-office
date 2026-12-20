using System.Text.Json;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Attendance.Services;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Scheduling.Entities;

namespace Cirvo.Application.Features.Attendance;

public sealed record AttendanceAdjustmentDto(
    Guid Id,
    AttendanceStatus PreviousStatus,
    AttendanceStatus NewStatus,
    string Reason,
    Guid AdjustedByMemberId,
    Guid? CorrectionRequestId,
    DateTimeOffset CreatedAt);
