using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

internal sealed class TransitionSessionStatusCommandHandler(
    ISchedulingStore store,
    TimeProvider clock,
    IAuditTrail audit)
    : ICommandHandler<TransitionSessionStatusCommand>
{
    public async Task<Result> Handle(TransitionSessionStatusCommand request, CancellationToken cancellationToken)
    {
        var session = await store.FindSessionByIdAsync(request.SessionId, cancellationToken);
        if (session is null)
        {
            return Error.NotFound(ErrorCodes.Scheduling.SessionNotFound, "Scheduled session not found.");
        }

        var now = clock.GetUtcNow();
        if (request.NextStatus == SessionStatus.Cancelled && session.StartsAtUtc <= now)
        {
            return Error.Conflict(ErrorCodes.Scheduling.PastSessionImmutable, "Past sessions cannot be cancelled.");
        }

        var previousStatus = session.Status;
        if (!session.TryTransitionTo(request.NextStatus, now, request.Reason))
        {
            return Error.Conflict(ErrorCodes.Scheduling.InvalidTransition, $"Cannot transition from {previousStatus} to {request.NextStatus}.");
        }

        audit.Record(
            AuditCategory.Schedule,
            "session.status.changed",
            "ScheduledSession",
            session.Id.Value.ToString(),
            reason: request.Reason,
            beforeJson: JsonSerializer.Serialize(new { Status = previousStatus }),
            afterJson: JsonSerializer.Serialize(new { session.Status }));

        await store.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
