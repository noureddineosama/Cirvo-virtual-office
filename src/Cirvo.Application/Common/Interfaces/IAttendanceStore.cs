using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Scheduling.Entities;
using Cirvo.Domain.Tenancy.Entities;

namespace Cirvo.Application.Common.Interfaces;

public interface IAttendanceStore
{
    Task<OrganizationMember?> GetMemberByUserIdAsync(UserId userId, CancellationToken cancellationToken = default);

    Task<OrganizationMember?> GetMemberByIdAsync(MemberId memberId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrganizationMember>> GetExpectedMembersForSessionAsync(ScheduledSession session, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MemberId>> GetMentorCohortMemberIdsAsync(MemberId mentorMemberId, CancellationToken cancellationToken = default);

    Task<TeamId?> GetPrimaryTeamIdForMemberAsync(MemberId memberId, CancellationToken cancellationToken = default);

    Task<ScheduledSession?> FindScheduledSessionByIdAsync(ScheduledSessionId sessionId, CancellationToken cancellationToken = default);

    Task<bool> HasApprovedAbsenceOnDateAsync(MemberId memberId, DateOnly date, CancellationToken cancellationToken = default);

    Task<bool> EventExistsAsync(AttendanceEventId eventId, CancellationToken cancellationToken = default);

    void AddEvent(AttendanceEvent attendanceEvent);

    Task<IReadOnlyList<AttendanceEvent>> ListEventsAsync(ScheduledSessionId sessionId, MemberId memberId, CancellationToken cancellationToken = default);

    Task<AttendanceSession?> FindAttendanceSessionAsync(ScheduledSessionId sessionId, MemberId memberId, CancellationToken cancellationToken = default);

    Task<AttendanceSession?> FindAttendanceSessionByIdAsync(AttendanceSessionId id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AttendanceSession>> ListAttendanceSessionsAsync(
        ScheduledSessionId? scheduledSessionId,
        MemberId? memberId,
        DateTimeOffset? fromUtc,
        DateTimeOffset? toUtc,
        CancellationToken cancellationToken = default);

    void AddAttendanceSession(AttendanceSession session);

    Task ReplaceIntervalsAsync(AttendanceSessionId attendanceSessionId, IReadOnlyList<ConnectionInterval> newIntervals, CancellationToken cancellationToken = default);

    void AddAdjustment(AttendanceAdjustment adjustment);

    Task<IReadOnlyList<AttendanceAdjustment>> ListAdjustmentsAsync(AttendanceSessionId attendanceSessionId, CancellationToken cancellationToken = default);

    void AddCorrectionRequest(CorrectionRequest request);

    Task<CorrectionRequest?> FindCorrectionRequestByIdAsync(CorrectionRequestId id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CorrectionRequest>> ListCorrectionRequestsAsync(CorrectionState? state, MemberId? requesterFilter, CancellationToken cancellationToken = default);

    Task<StudentStanding?> FindStudentStandingAsync(MemberId memberId, StandingPeriod period, DateOnly periodStart, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<StudentStanding>> ListStudentStandingsAsync(StandingPeriod? period, MemberId? memberId, CancellationToken cancellationToken = default);

    void AddStudentStanding(StudentStanding standing);

    Task<(int TotalRequired, int Attended, bool HasPendingReview)> GetMemberAttendanceStatsAsync(MemberId memberId, DateTimeOffset fromUtc, DateTimeOffset toUtc, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
