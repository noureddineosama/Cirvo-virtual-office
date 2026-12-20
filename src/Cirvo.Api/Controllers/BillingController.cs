using Asp.Versioning;
using Cirvo.Api.Common;
using Cirvo.Api.Contracts.Billing;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Billing;
using Cirvo.Domain.Common.Identifiers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Controllers;

[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/billing")]
[Authorize]
public sealed class BillingController(ISender sender, IApiProblemFactory problems) : ApiControllerBase(sender, problems)
{
    [HttpGet("plans")]
    [AllowAnonymous]
    [ProducesResponseType<IReadOnlyList<PlanDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListPlans(CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new ListPlansQuery(), cancellationToken), Ok);

    [HttpGet("overview")]
    [ProducesResponseType<BillingOverviewDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOverview(CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new GetBillingOverviewQuery(), cancellationToken), Ok);

    [HttpPut("subscription/plan")]
    [ProducesResponseType<SubscriptionDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ChangePlan([FromBody] ChangePlanRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new ChangePlanCommand(request.PlanCode, request.Interval), cancellationToken), Ok);

    [HttpPut("subscription/seats")]
    [ProducesResponseType<SubscriptionDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateSeats([FromBody] UpdateSeatsRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new UpdateSeatsCommand(request.Seats), cancellationToken), Ok);

    [HttpPost("subscription/status")]
    [ProducesResponseType<SubscriptionDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> TransitionStatus([FromBody] TransitionSubscriptionStatusRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(
                new TransitionSubscriptionStatusCommand(request.TargetStatus, request.Interval, request.GracePeriodDays, request.Reason),
                cancellationToken),
            Ok);

    [HttpPost("invoices")]
    [ProducesResponseType<InvoiceDto>(StatusCodes.Status201Created)]
    public async Task<IActionResult> IssueInvoice([FromBody] IssueManualInvoiceRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(
                new IssueManualInvoiceCommand(request.PeriodStart, request.PeriodEnd, request.OverrideAmountMinor),
                cancellationToken),
            v => StatusCode(StatusCodes.Status201Created, v));

    [HttpPost("invoices/{id:guid}/pay")]
    [ProducesResponseType<InvoiceDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> MarkInvoicePaid(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await Sender.Send(new MarkInvoicePaidCommand(new InvoiceId(id)), cancellationToken), Ok);
}
