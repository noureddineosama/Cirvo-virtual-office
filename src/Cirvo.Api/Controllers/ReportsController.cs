using System.Text;
using Asp.Versioning;
using Cirvo.Api.Common;
using Cirvo.Api.Contracts.Common;
using Cirvo.Api.Contracts.Reporting;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Reporting;
using Cirvo.Domain.Common.Identifiers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/reports")]
public sealed class ReportsController(ISender sender, IApiProblemFactory problems) : ApiControllerBase(sender, problems)
{
    [HttpGet("dashboard/admin")]
    [Authorize]
    public async Task<IActionResult> AdminDashboard(
        [FromQuery] DateTimeOffset? fromUtc = null,
        [FromQuery] DateTimeOffset? toUtc = null,
        CancellationToken cancellationToken = default) =>
        ToActionResult(await Sender.Send(new GetAdminDashboardQuery(fromUtc, toUtc), cancellationToken), Ok);

    [HttpGet("dashboard/mentor")]
    [Authorize]
    public async Task<IActionResult> MentorDashboard(
        [FromQuery] DateTimeOffset? fromUtc = null,
        [FromQuery] DateTimeOffset? toUtc = null,
        CancellationToken cancellationToken = default) =>
        ToActionResult(await Sender.Send(new GetMentorDashboardQuery(fromUtc, toUtc), cancellationToken), Ok);

    [HttpGet("dashboard/student")]
    [Authorize]
    public async Task<IActionResult> StudentDashboard(
        [FromQuery] DateTimeOffset? fromUtc = null,
        [FromQuery] DateTimeOffset? toUtc = null,
        CancellationToken cancellationToken = default) =>
        ToActionResult(await Sender.Send(new GetStudentDashboardQuery(fromUtc, toUtc), cancellationToken), Ok);

    [HttpGet("attendance")]
    [Authorize]
    public async Task<IActionResult> AttendanceReport(
        [FromQuery] DateTimeOffset? fromUtc = null,
        [FromQuery] DateTimeOffset? toUtc = null,
        [FromQuery] Guid? teamId = null,
        [FromQuery] Guid? memberId = null,
        [FromQuery] bool includeOptional = false,
        CancellationToken cancellationToken = default) =>
        ToActionResult(
            await Sender.Send(new GetAttendanceReportQuery(
                fromUtc,
                toUtc,
                teamId is { } tid ? new TeamId(tid) : null,
                memberId is { } mid ? new MemberId(mid) : null,
                includeOptional), cancellationToken),
            Ok);

    [HttpGet("attendance/export.csv")]
    [Authorize]
    public async Task<IActionResult> ExportCsv(
        [FromQuery] DateTimeOffset? fromUtc = null,
        [FromQuery] DateTimeOffset? toUtc = null,
        [FromQuery] Guid? teamId = null,
        [FromQuery] Guid? memberId = null,
        CancellationToken cancellationToken = default) =>
        ToActionResult(
            await Sender.Send(new StreamAttendanceCsvQuery(
                fromUtc,
                toUtc,
                teamId is { } tid ? new TeamId(tid) : null,
                memberId is { } mid ? new MemberId(mid) : null), cancellationToken),
            payload => File(Encoding.UTF8.GetBytes(payload.CsvContent), "text/csv; charset=utf-8", payload.FileName));

    [HttpPost("exports")]
    [Authorize]
    public async Task<IActionResult> CreateExportJob([FromBody] CreateExportJobRequest? request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new CreateExportJobCommand(
                request?.FromUtc,
                request?.ToUtc,
                request?.TeamId is { } tid ? new TeamId(tid) : null,
                request?.MemberId is { } mid ? new MemberId(mid) : null), cancellationToken),
            job => StatusCode(StatusCodes.Status201Created, job));

    [HttpGet("exports")]
    [Authorize]
    public async Task<IActionResult> ListExportJobs(CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new ListExportJobsQuery(), cancellationToken), Ok);

    [HttpGet("exports/{id:guid}/download")]
    [Authorize]
    public async Task<IActionResult> DownloadExportJob(
        Guid id,
        [FromQuery] long exp,
        [FromQuery] string sig,
        CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new DownloadExportJobQuery(new ExportJobId(id), exp, sig), cancellationToken),
            payload => File(Encoding.UTF8.GetBytes(payload.CsvContent), "text/csv; charset=utf-8", payload.FileName));

    [HttpGet("schedules")]
    [Authorize]
    public async Task<IActionResult> ListSchedules(CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new ListReportSchedulesQuery(), cancellationToken), Ok);

    [HttpPost("schedules")]
    [Authorize]
    public async Task<IActionResult> CreateSchedule([FromBody] CreateReportScheduleRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new CreateReportScheduleCommand(
                request.Frequency,
                request.DayOfWeek,
                request.SendAtLocalTime,
                request.RecipientsJson), cancellationToken),
            id => StatusCode(StatusCodes.Status201Created, new CreatedResponse(id)));

    [HttpDelete("schedules/{id:guid}")]
    [Authorize]
    public async Task<IActionResult> DeleteSchedule(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new DeleteReportScheduleCommand(new ReportScheduleId(id)), cancellationToken), NoContent);
}
