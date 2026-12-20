using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Organization;

public sealed record UpdateOrganizationCommand(
    string? Name,
    string? TimeZoneId,
    string? Language,
    DayOfWeek? WeekStartsOn,
    GuestApprovalMode? GuestApproval,
    bool? RecordingsAllowed,
    bool? MentorsMayRecord,
    int? SessionTimeoutMinutes,
    int? RecordingRetentionDays) : ICommand<OrganizationDetailsDto>, IRequirePermission
{
    public string Permission => Permissions.OrganizationManage;
}
