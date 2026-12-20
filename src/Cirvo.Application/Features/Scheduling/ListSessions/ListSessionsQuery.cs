using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

public sealed record ListSessionsQuery(
    DateTimeOffset? FromUtc,
    DateTimeOffset? ToUtc,
    TeamId? TeamId,
    bool IncludeOptional = true)
    : IQuery<IReadOnlyList<ScheduledSessionDto>>, IRequirePermission
{
    public string Permission => Permissions.SchedulesView;
}
