using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Scheduling.Entities;
using Cirvo.Domain.Tenancy.Entities;

namespace Cirvo.Application.Common.Interfaces;

public interface ISchedulingStore
{
    Task<Organization?> GetCurrentOrganizationAsync(CancellationToken cancellationToken = default);

    Task<AttendancePolicy?> GetLatestAttendancePolicyAsync(CancellationToken cancellationToken = default);

    Task<OrganizationMember?> GetMemberByUserIdAsync(UserId userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TeamId>> GetMemberTeamIdsAsync(MemberId memberId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TeamId>> GetMentorTeamIdsAsync(MemberId mentorMemberId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ScheduleRule>> ListRulesAsync(CancellationToken cancellationToken = default);

    Task<ScheduleRule?> FindRuleByIdAsync(ScheduleRuleId id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ScheduleRuleVersion>> ListRuleVersionsAsync(ScheduleRuleId ruleId, CancellationToken cancellationToken = default);

    void AddRule(ScheduleRule rule);

    void AddRuleVersion(ScheduleRuleVersion version);

    void AddRuleMember(ScheduleRuleMember ruleMember);

    Task<IReadOnlyList<ScheduledSession>> ListSessionsAsync(
        DateTimeOffset? fromUtc,
        DateTimeOffset? toUtc,
        TeamId? teamId,
        bool includeOptional,
        CancellationToken cancellationToken = default);

    Task<ScheduledSession?> FindSessionByIdAsync(ScheduledSessionId id, CancellationToken cancellationToken = default);

    Task<bool> SessionExistsForRuleAtAsync(ScheduleRuleId ruleId, DateTimeOffset startsAtUtc, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ScheduledSession>> FindOverlappingSessionsAsync(
        DateTimeOffset startsAtUtc,
        DateTimeOffset endsAtUtc,
        TeamId? teamId,
        RoomId? roomId,
        ScheduledSessionId? excludeSessionId = null,
        CancellationToken cancellationToken = default);

    void AddSession(ScheduledSession session);

    Task<IReadOnlyList<SessionNote>> ListSessionNotesAsync(ScheduledSessionId sessionId, CancellationToken cancellationToken = default);

    void AddSessionNote(SessionNote note);

    Task<IReadOnlyList<Holiday>> ListHolidaysAsync(DateOnly? fromDate, DateOnly? toDate, CancellationToken cancellationToken = default);

    Task<Holiday?> FindHolidayByIdAsync(HolidayId id, CancellationToken cancellationToken = default);

    void AddHoliday(Holiday holiday);

    void RemoveHoliday(Holiday holiday);

    Task<IReadOnlyList<Absence>> ListAbsencesAsync(MemberId? memberId, AbsenceStatus? status, CancellationToken cancellationToken = default);

    Task<Absence?> FindAbsenceByIdAsync(AbsenceId id, CancellationToken cancellationToken = default);

    void AddAbsence(Absence absence);

    Task<IReadOnlyList<UserId>> GetAffectedUserIdsAsync(TeamId? teamId, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
