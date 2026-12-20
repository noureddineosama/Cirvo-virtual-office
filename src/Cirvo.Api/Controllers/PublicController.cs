using Asp.Versioning;
using Cirvo.Api.Common;
using Cirvo.Api.Contracts.Common;
using Cirvo.Api.Contracts.Public;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Public;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.Api.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/public")]
public sealed class PublicController(ISender sender, IApiProblemFactory problems) : ApiControllerBase(sender, problems)
{
    [HttpPost("company-registrations")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(CreatedResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> RegisterCompany([FromBody] SubmitCompanyRegistrationRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new SubmitCompanyRegistrationCommand(request.CompanyName, request.ApplicantName, request.PhoneE164, request.Password, request.StudentCountBand, request.TermsVersion), cancellationToken),
            id => StatusCode(StatusCodes.Status201Created, new CreatedResponse(id)));

    [HttpPost("contact")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(CreatedResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Contact([FromBody] SubmitContactLeadRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new SubmitContactLeadCommand(request.Name, request.Organization, request.PhoneE164, request.Email, request.TeamSizeBand, request.Message), cancellationToken),
            id => StatusCode(StatusCodes.Status201Created, new CreatedResponse(id)));

    [HttpPost("sales-leads")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(CreatedResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> SalesLead([FromBody] SubmitSalesLeadRequest request, CancellationToken cancellationToken) =>
        ToActionResult(
            await Sender.Send(new SubmitSalesLeadCommand(request.ContactName, request.PhoneE164, request.Email, request.Notes), cancellationToken),
            id => StatusCode(StatusCodes.Status201Created, new CreatedResponse(id)));

    [HttpGet("help-articles")]
    [AllowAnonymous]
    public async Task<IActionResult> HelpArticles(
        [FromQuery] string? language = null,
        [FromQuery] string? category = null,
        [FromQuery] int limit = CursorCodec.DefaultLimit,
        [FromQuery] string? cursor = null,
        CancellationToken cancellationToken = default) =>
        ToActionResult(await Sender.Send(new ListHelpArticlesQuery(language, category, limit, cursor), cancellationToken), Ok);
}
