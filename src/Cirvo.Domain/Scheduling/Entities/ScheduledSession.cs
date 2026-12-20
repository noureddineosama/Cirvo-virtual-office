using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Scheduling.Entities;

/// <summary>Materialized occurrence in UTC with a policy snapshot. Statuses: Scheduled → Live → Ended → Finalized (or Cancelled).</summary>
public sealed class ScheduledSession : TenantAggregate<ScheduledSessionId>
{
    private ScheduledSession()
    {
    }

    private readonly List<SessionNote> _notes = [];

    public IReadOnlyCollection<SessionNote> Notes => _notes;

    public ScheduleRuleId? RuleId { get; private set; }

    public ScheduleRuleVersionId? RuleVersionId { get; private set; }

    public ScheduleKind Kind { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public TeamId? TeamId { get; private set; }

    public WorkspaceId? WorkspaceId { get; private set; }

    public RoomId? RoomId { get; private set; }

    public DateTimeOffset StartsAtUtc { get; private set; }

    public DateTimeOffset EndsAtUtc { get; private set; }

    public string TimeZoneId { get; private set; } = "UTC";

    public int GraceMinutes { get; private set; }

    public bool CountsTowardAttendance { get; private set; } = true;

    /// <summary>Attendance policy as it was when the session was materialized (jsonb).</summary>
    public string PolicySnapshotJson { get; private set; } = "{}";

    public SessionStatus Status { get; private set; }

    public DateTimeOffset VerificationWindowEndsAtUtc { get; private set; }

    public DateTimeOffset? FinalizedAt { get; private set; }

    public string? CancelledReason { get; private set; }

    public static ScheduledSession Materialize(
        ScheduleRuleId? ruleId,
        ScheduleRuleVersionId? versionId,
        ScheduleKind kind,
        string title,
        DateTimeOffset startsUtc,
        DateTimeOffset endsUtc,
        string timeZoneId,
        int graceMinutes,
        string policySnapshotJson,
        DateTimeOffset verificationEndsUtc,
        TeamId? teamId = null,
        WorkspaceId? workspaceId = null,
        RoomId? roomId = null,
        bool countsTowardAttendance = true) => new()
        {
            Id = ScheduledSessionId.New(),
            RuleId = ruleId,
            RuleVersionId = versionId,
            Kind = kind,
            Title = Guard.AgainstNullOrWhiteSpace(title),
            TeamId = teamId,
            WorkspaceId = workspaceId,
            RoomId = roomId,
            StartsAtUtc = startsUtc,
            EndsAtUtc = endsUtc > startsUtc ? endsUtc : throw new ArgumentException("A session must end after it starts.", nameof(endsUtc)),
            TimeZoneId = Guard.AgainstNullOrWhiteSpace(timeZoneId),
            GraceMinutes = graceMinutes,
            CountsTowardAttendance = countsTowardAttendance,
            PolicySnapshotJson = policySnapshotJson,
            VerificationWindowEndsAtUtc = verificationEndsUtc,
            Status = SessionStatus.Scheduled,
        };

    public bool IsMutable(DateTimeOffset now) => Status == SessionStatus.Scheduled && StartsAtUtc > now;

    public bool TryTransitionTo(SessionStatus next, DateTimeOffset now, string? cancelReason = null)
    {
        switch (Status, next)
        {
            case (SessionStatus.Scheduled, SessionStatus.Live):
                Status = SessionStatus.Live;
                return true;
            case (SessionStatus.Live, SessionStatus.Ended):
            case (SessionStatus.Scheduled, SessionStatus.Ended):
                Status = SessionStatus.Ended;
                return true;
            case (SessionStatus.Ended, SessionStatus.Finalized):
                Status = SessionStatus.Finalized;
                FinalizedAt = now;
                return true;
            case (SessionStatus.Scheduled, SessionStatus.Cancelled):
                Status = SessionStatus.Cancelled;
                CancelledReason = string.IsNullOrWhiteSpace(cancelReason) ? null : cancelReason.Trim();
                return true;
            default:
                return false;
        }
    }
}
