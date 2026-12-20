using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Reporting.Entities;
using Cirvo.Domain.Tenancy.Entities;

namespace Cirvo.Application.Common.Interfaces;

public interface IReportingStore
{
    Task<Organization?> GetCurrentOrganizationAsync(CancellationToken cancellationToken = default);

    Task<AttendancePolicy?> GetLatestAttendancePolicyAsync(CancellationToken cancellationToken = default);

    Task<OrganizationMember?> GetMemberByUserIdAsync(UserId userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TeamId>> GetMentorTeamIdsAsync(MemberId mentorMemberId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MemberId>> GetMentorCohortMemberIdsAsync(MemberId mentorMemberId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AttendanceReportRow>> QueryAttendanceReportRowsAsync(
        DateTimeOffset? fromUtc,
        DateTimeOffset? toUtc,
        TeamId? teamId,
        IReadOnlyCollection<MemberId>? allowedMemberIds,
        bool includeOptional = false,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TeamAttendanceAggregate>> QueryTeamComparisonAsync(
        DateTimeOffset fromUtc,
        DateTimeOffset toUtc,
        CancellationToken cancellationToken = default);

    Task<int> CountPresentNowAsync(DateTimeOffset nowUtc, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DailyAttendanceSummary>> ListDailySummariesAsync(DateOnly fromDate, DateOnly toDate, TeamId? teamId, CancellationToken cancellationToken = default);

    Task<DailyAttendanceSummary?> FindDailySummaryAsync(DateOnly date, TeamId? teamId, CancellationToken cancellationToken = default);

    void AddDailySummary(DailyAttendanceSummary summary);

    Task<MemberPeriodSummary?> FindMemberPeriodSummaryAsync(MemberId memberId, SummaryPeriod period, DateOnly periodStart, CancellationToken cancellationToken = default);

    void AddMemberPeriodSummary(MemberPeriodSummary summary);

    Task<IReadOnlyList<ReportSchedule>> ListReportSchedulesAsync(CancellationToken cancellationToken = default);

    Task<ReportSchedule?> FindReportScheduleByIdAsync(ReportScheduleId id, CancellationToken cancellationToken = default);

    void AddReportSchedule(ReportSchedule schedule);

    void RemoveReportSchedule(ReportSchedule schedule);

    Task<IReadOnlyList<ExportJob>> ListExportJobsAsync(MemberId? requestedByFilter, CancellationToken cancellationToken = default);

    Task<ExportJob?> FindExportJobByIdAsync(ExportJobId id, CancellationToken cancellationToken = default);

    void AddExportJob(ExportJob job);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
