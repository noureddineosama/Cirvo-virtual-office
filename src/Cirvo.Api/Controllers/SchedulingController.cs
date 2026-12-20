using Asp.Versioning;
using Cirvo.Api.Common;
using Cirvo.Api.Contracts.Common;
using Cirvo.Api.Contracts.Scheduling;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Scheduling;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
public sealed class SchedulingController(ISender sender, IApiProblemFactory problems) : ApiControllerBase(sender, problems)
{
    [HttpGet("schedules")]
    [Authorize]
    public async Task<IActionResult> ListRules(CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new ListScheduleRulesQuery(), cancellationToken), Ok);

    [HttpPost("schedules")]
    [Authorize]
    public async Task<IActionResult> CreateRule([FromBody] CreateScheduleRuleRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new CreateScheduleRuleCommand(
                request.Name,
                request.Kind,
                request.Audience,
                request.TeamId is { } tid ? new TeamId(tid) : null,
                request.WorkspaceId is { } wid ? new WorkspaceId(wid) : null,
                request.RoomId is { } rid ? new RoomId(rid) : null,
                request.EffectiveFrom,
                request.Days,
                request.StartLocalTime,
                request.EndLocalTime,
                request.TimeZoneId,
                request.GraceMinutes,
                request.CountsTowardAttendance,
                request.MemberIds?.Select(id => new MemberId(id)).ToList()), cancellationToken),
            id => StatusCode(StatusCodes.Status201Created, new CreatedResponse(id)));

    [HttpPatch("schedules/{id:guid}")]
    [Authorize]
    public async Task<IActionResult> UpdateRule(Guid id, [FromBody] UpdateScheduleRuleRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new UpdateScheduleRuleCommand(
                new ScheduleRuleId(id),
                request.Name,
                request.EffectiveFrom,
                request.Days,
                request.StartLocalTime,
                request.EndLocalTime,
                request.TimeZoneId,
                request.GraceMinutes,
                request.CountsTowardAttendance), cancellationToken),
            version => Ok(new { versionNumber = version }));

    [HttpDelete("schedules/{id:guid}")]
    [Authorize]
    public async Task<IActionResult> EndRule(Guid id, [FromBody] EndScheduleRuleRequest? request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new EndScheduleRuleCommand(new ScheduleRuleId(id), request?.Reason), cancellationToken), NoContent);

    [HttpPost("schedules/materialize")]
    [Authorize]
    public async Task<IActionResult> Materialize([FromBody] MaterializeScheduleRequest? request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new MaterializeScheduleSessionsCommand(request?.DaysAhead ?? 14, request?.StartDate), cancellationToken),
            Ok);

    [HttpPost("schedules/conflicts")]
    [Authorize]
    public async Task<IActionResult> CheckConflicts([FromBody] CheckConflictsRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new CheckScheduleConflictsQuery(
                request.StartsAtUtc,
                request.EndsAtUtc,
                request.TeamId is { } tid ? new TeamId(tid) : null,
                request.RoomId is { } rid ? new RoomId(rid) : null,
                request.ExcludeSessionId is { } eid ? new ScheduledSessionId(eid) : null), cancellationToken),
            Ok);

    [HttpGet("schedules/teams/{teamId:guid}/calendar")]
    [Authorize]
    public async Task<IActionResult> TeamCalendar(
        Guid teamId,
        [FromQuery] DateTimeOffset? fromUtc = null,
        [FromQuery] DateTimeOffset? toUtc = null,
        CancellationToken cancellationToken = default) =>
        ToActionResult(await Sender.Send(new GetTeamCalendarQuery(new TeamId(teamId), fromUtc, toUtc), cancellationToken), Ok);

    [HttpGet("sessions")]
    [Authorize]
    public async Task<IActionResult> ListSessions(
        [FromQuery] DateTimeOffset? fromUtc = null,
        [FromQuery] DateTimeOffset? toUtc = null,
        [FromQuery] Guid? teamId = null,
        [FromQuery] bool includeOptional = true,
        CancellationToken cancellationToken = default) =>
        ToActionResult(
            await Sender.Send(new ListSessionsQuery(fromUtc, toUtc, teamId is { } tid ? new TeamId(tid) : null, includeOptional), cancellationToken),
            Ok);

    [HttpPost("sessions")]
    [Authorize]
    public async Task<IActionResult> CreateOneOffSession([FromBody] CreateOneOffSessionRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new CreateOneOffSessionCommand(
                request.Title,
                request.Kind,
                request.TeamId is { } tid ? new TeamId(tid) : null,
                request.WorkspaceId is { } wid ? new WorkspaceId(wid) : null,
                request.RoomId is { } rid ? new RoomId(rid) : null,
                request.LocalDate,
                request.StartLocalTime,
                request.EndLocalTime,
                request.TimeZoneId,
                request.GraceMinutes,
                request.CountsTowardAttendance), cancellationToken),
            id => StatusCode(StatusCodes.Status201Created, new CreatedResponse(id)));

    [HttpPost("sessions/{id:guid}/status")]
    [Authorize]
    public async Task<IActionResult> TransitionSessionStatus(Guid id, [FromBody] TransitionSessionStatusRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new TransitionSessionStatusCommand(new ScheduledSessionId(id), request.NextStatus, request.Reason), cancellationToken),
            NoContent);

    [HttpGet("sessions/{id:guid}/notes")]
    [Authorize]
    public async Task<IActionResult> ListNotes(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new ListSessionNotesQuery(new ScheduledSessionId(id)), cancellationToken), Ok);

    [HttpPost("sessions/{id:guid}/notes")]
    [Authorize]
    public async Task<IActionResult> AddNote(Guid id, [FromBody] AddSessionNoteRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new AddSessionNoteCommand(new ScheduledSessionId(id), request.Body), cancellationToken),
            noteId => StatusCode(StatusCodes.Status201Created, new CreatedResponse(noteId)));

    [HttpGet("holidays")]
    [Authorize]
    public async Task<IActionResult> ListHolidays(
        [FromQuery] DateOnly? fromDate = null,
        [FromQuery] DateOnly? toDate = null,
        CancellationToken cancellationToken = default) =>
        ToActionResult(await Sender.Send(new ListHolidaysQuery(fromDate, toDate), cancellationToken), Ok);

    [HttpPost("holidays")]
    [Authorize]
    public async Task<IActionResult> CreateHoliday([FromBody] CreateHolidayRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new CreateHolidayCommand(request.Name, request.Date, request.TeamId is { } tid ? new TeamId(tid) : null), cancellationToken),
            id => StatusCode(StatusCodes.Status201Created, new CreatedResponse(id)));

    [HttpDelete("holidays/{id:guid}")]
    [Authorize]
    public async Task<IActionResult> DeleteHoliday(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new DeleteHolidayCommand(new HolidayId(id)), cancellationToken), NoContent);

    [HttpGet("absences")]
    [Authorize]
    public async Task<IActionResult> ListAbsences(
        [FromQuery] Guid? memberId = null,
        [FromQuery] AbsenceStatus? status = null,
        CancellationToken cancellationToken = default) =>
        ToActionResult(
            await Sender.Send(new ListAbsencesQuery(memberId is { } mid ? new MemberId(mid) : null, status), cancellationToken),
            Ok);

    [HttpPost("absences")]
    [Authorize]
    public async Task<IActionResult> RequestAbsence([FromBody] RequestAbsenceRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new RequestAbsenceCommand(
                request.MemberId is { } mid ? new MemberId(mid) : null,
                request.FromDate,
                request.ToDate,
                request.Reason), cancellationToken),
            id => StatusCode(StatusCodes.Status201Created, new CreatedResponse(id)));

    [HttpPost("absences/{id:guid}/decision")]
    [Authorize]
    public async Task<IActionResult> DecideAbsence(Guid id, [FromBody] DecideAbsenceRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new DecideAbsenceCommand(new AbsenceId(id), request.Approve), cancellationToken),
            NoContent);

    [HttpGet("me/schedule")]
    [Authorize]
    public async Task<IActionResult> GetMySchedule(
        [FromQuery] DateTimeOffset? fromUtc = null,
        [FromQuery] DateTimeOffset? toUtc = null,
        CancellationToken cancellationToken = default) =>
        ToActionResult(await Sender.Send(new GetMyScheduleQuery(fromUtc, toUtc), cancellationToken), Ok);
}
