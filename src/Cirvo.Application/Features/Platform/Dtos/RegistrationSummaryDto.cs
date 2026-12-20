namespace Cirvo.Application.Features.Platform;

public sealed record RegistrationSummaryDto(
    Guid Id,
    string CompanyName,
    string ApplicantName,
    string PhoneE164,
    string StudentCountBand,
    string Status,
    string? RejectionReason,
    Guid? OrganizationId,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ReviewedAt);
