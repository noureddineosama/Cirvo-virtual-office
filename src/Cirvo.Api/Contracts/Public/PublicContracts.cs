namespace Cirvo.Api.Contracts.Public;

public sealed record SubmitCompanyRegistrationRequest(
    string CompanyName,
    string ApplicantName,
    string PhoneE164,
    string Password,
    string StudentCountBand,
    string TermsVersion);

public sealed record SubmitContactLeadRequest(
    string Name,
    string? Organization,
    string PhoneE164,
    string? Email,
    string? TeamSizeBand,
    string Message);

public sealed record SubmitSalesLeadRequest(
    string ContactName,
    string PhoneE164,
    string? Email,
    string? Notes);
