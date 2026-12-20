using System.Text.Json;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Attendance.Services;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Scheduling.Entities;

namespace Cirvo.Application.Features.Attendance;

public sealed record CorrectionRequestDto(
    Guid Id,
    Guid AttendanceSessionId,
    Guid RequesterMemberId,
    AttendanceStatus CurrentStatus,
    AttendanceStatus RequestedStatus,
    string Reason,
    CorrectionState State,
    Guid? ReviewedByMemberId,
    DateTimeOffset? ReviewedAt,
    string? ReviewNote,
    DateTimeOffset CreatedAt);
