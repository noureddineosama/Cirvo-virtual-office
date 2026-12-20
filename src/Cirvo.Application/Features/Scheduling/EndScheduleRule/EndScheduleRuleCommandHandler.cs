using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

internal sealed class EndScheduleRuleCommandHandler(
    ISchedulingStore store,
    TimeProvider clock,
    IAuditTrail audit)
    : ICommandHandler<EndScheduleRuleCommand>
{
    public async Task<Result> Handle(EndScheduleRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await store.FindRuleByIdAsync(request.RuleId, cancellationToken);
        if (rule is null)
        {
            return Error.NotFound(ErrorCodes.Scheduling.RuleNotFound, "Schedule rule not found.");
        }

        var now = clock.GetUtcNow();
        rule.End(now);

        // Cancel only future Scheduled sessions belonging to this rule; past/live/finalized sessions remain immutable.
        var futureSessions = await store.ListSessionsAsync(now, null, rule.TeamId, includeOptional: true, cancellationToken);
        foreach (var session in futureSessions.Where(s => s.RuleId == rule.Id && s.IsMutable(now)))
        {
            session.TryTransitionTo(SessionStatus.Cancelled, now, request.Reason ?? "Schedule rule ended");
        }

        audit.Record(AuditCategory.Schedule, "schedule.rule.ended", "ScheduleRule", rule.Id.Value.ToString(), reason: request.Reason);
        await store.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
