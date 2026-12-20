using System.Text.Json;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Attendance.Services;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Scheduling.Entities;

namespace Cirvo.Application.Features.Attendance;

public sealed record ConnectionIntervalDto(
    Guid Id,
    IntervalKind Kind,
    DateTimeOffset StartedAt,
    DateTimeOffset? EndedAt,
    string? ConnectionId);
