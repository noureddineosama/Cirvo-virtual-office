using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

public sealed record GetTeamCalendarQuery(TeamId TeamId, DateTimeOffset? FromUtc, DateTimeOffset? ToUtc)
    : IQuery<IReadOnlyList<ScheduledSessionDto>>, IRequirePermission
{
    public string Permission => Permissions.SchedulesView;
}
