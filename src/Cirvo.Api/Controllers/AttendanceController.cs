using Asp.Versioning;
using Cirvo.Api.Common;
using Cirvo.Api.Contracts.Attendance;
using Cirvo.Api.Contracts.Common;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Attendance;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/attendance")]
public sealed class AttendanceController(ISender sender, IApiProblemFactory problems) : ApiControllerBase(sender, problems)
{
    [HttpPost("events")]
    [Authorize]
    public async Task<IActionResult> IngestEvent([FromBody] IngestAttendanceEventRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new IngestAttendanceEventCommand(
                new AttendanceEventId(request.EventId),
                new ScheduledSessionId(request.SessionId),
                new MemberId(request.MemberId),
                request.Type,
                request.ClientReportedAt,
                request.ConnectionId,
                request.ServerTimestampOverride), cancellationToken),
            Ok);

    [HttpPost("sessions/{sessionId:guid}/recalculate")]
    [Authorize]
    public async Task<IActionResult> RecalculateSession(Guid sessionId, [FromBody] RecalculateAttendanceRequest? request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new RecalculateSessionAttendanceCommand(new ScheduledSessionId(sessionId), request?.AsOfUtc), cancellationToken),
            count => Ok(new { recalculated = count }));

    [HttpPost("sessions/{sessionId:guid}/finalize")]
    [Authorize]
    public async Task<IActionResult> FinalizeSession(Guid sessionId, [FromBody] RecalculateAttendanceRequest? request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new FinalizeSessionAttendanceCommand(new ScheduledSessionId(sessionId), request?.AsOfUtc), cancellationToken),
            count => Ok(new { finalized = count }));

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> List(
        [FromQuery] Guid? scheduledSessionId = null,
        [FromQuery] Guid? memberId = null,
        [FromQuery] DateTimeOffset? fromUtc = null,
        [FromQuery] DateTimeOffset? toUtc = null,
        CancellationToken cancellationToken = default) =>
        ToActionResult(
            await Sender.Send(new ListAttendanceSessionsQuery(
                scheduledSessionId is { } sid ? new ScheduledSessionId(sid) : null,
                memberId is { } mid ? new MemberId(mid) : null,
                fromUtc,
                toUtc), cancellationToken),
            Ok);

    [HttpGet("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Detail(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new GetAttendanceSessionDetailQuery(new AttendanceSessionId(id)), cancellationToken), Ok);

    [HttpPost("{id:guid}/adjustments")]
    [Authorize]
    public async Task<IActionResult> Adjust(Guid id, [FromBody] AdjustAttendanceRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new AdjustAttendanceCommand(new AttendanceSessionId(id), request.NewStatus, request.Reason), cancellationToken),
            adjId => StatusCode(StatusCodes.Status201Created, new CreatedResponse(adjId)));

    [HttpGet("corrections")]
    [Authorize]
    public async Task<IActionResult> ListCorrections([FromQuery] CorrectionState? state = null, CancellationToken cancellationToken = default) =>
        ToActionResult(await Sender.Send(new ListCorrectionRequestsQuery(state), cancellationToken), Ok);

    [HttpPost("{id:guid}/corrections")]
    [Authorize]
    public async Task<IActionResult> RequestCorrection(Guid id, [FromBody] RequestCorrectionRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new RequestCorrectionCommand(new AttendanceSessionId(id), request.RequestedStatus, request.Reason), cancellationToken),
            corrId => StatusCode(StatusCodes.Status201Created, new CreatedResponse(corrId)));

    [HttpPost("corrections/{id:guid}/review")]
    [Authorize]
    public async Task<IActionResult> ReviewCorrection(Guid id, [FromBody] ReviewCorrectionRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new ReviewCorrectionCommand(new CorrectionRequestId(id), request.Approve, request.ReviewNote), cancellationToken),
            NoContent);

    [HttpPost("corrections/{id:guid}/withdraw")]
    [Authorize]
    public async Task<IActionResult> WithdrawCorrection(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new WithdrawCorrectionCommand(new CorrectionRequestId(id)), cancellationToken), NoContent);

    [HttpGet("standings")]
    [Authorize]
    public async Task<IActionResult> ListStandings(
        [FromQuery] StandingPeriod? period = null,
        [FromQuery] Guid? memberId = null,
        CancellationToken cancellationToken = default) =>
        ToActionResult(
            await Sender.Send(new ListStudentStandingsQuery(period, memberId is { } mid ? new MemberId(mid) : null), cancellationToken),
            Ok);
}
