using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Platform.Entities;

/// <summary>The "Send request" from public sign-up; approved by a platform admin, which provisions the organization.</summary>
public sealed class CompanyRegistrationRequest : GlobalAggregate<CompanyRegistrationRequestId>
{
    private CompanyRegistrationRequest()
    {
    }

    public string CompanyName { get; private set; } = string.Empty;

    public string ApplicantName { get; private set; } = string.Empty;

    public string PhoneE164 { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public string StudentCountBand { get; private set; } = string.Empty;

    public string TermsVersion { get; private set; } = string.Empty;

    public DateTimeOffset TermsAcceptedAt { get; private set; }

    public RegistrationStatus Status { get; private set; }

    public string? RejectionReason { get; private set; }

    public UserId? ApplicantUserId { get; private set; }

    public OrganizationId? OrganizationId { get; private set; }

    public UserId? ReviewedBy { get; private set; }

    public DateTimeOffset? ReviewedAt { get; private set; }

    public static CompanyRegistrationRequest Submit(string companyName, string applicantName, string phoneE164, string passwordHash, string studentCountBand, string termsVersion, DateTimeOffset now) => new()
    {
        Id = CompanyRegistrationRequestId.New(),
        CompanyName = Guard.AgainstNullOrWhiteSpace(companyName),
        ApplicantName = Guard.AgainstNullOrWhiteSpace(applicantName),
        PhoneE164 = Guard.AgainstNullOrWhiteSpace(phoneE164),
        PasswordHash = Guard.AgainstNullOrWhiteSpace(passwordHash),
        StudentCountBand = studentCountBand,
        TermsVersion = Guard.AgainstNullOrWhiteSpace(termsVersion),
        TermsAcceptedAt = now,
        Status = RegistrationStatus.Pending,
    };

    public void Approve(UserId reviewedBy, OrganizationId organizationId, UserId applicantUserId, DateTimeOffset now)
    {
        Status = RegistrationStatus.Approved;
        ReviewedBy = reviewedBy;
        ReviewedAt = now;
        OrganizationId = organizationId;
        ApplicantUserId = applicantUserId;
    }

    public void Reject(UserId reviewedBy, string reason, DateTimeOffset now)
    {
        Status = RegistrationStatus.Rejected;
        ReviewedBy = reviewedBy;
        ReviewedAt = now;
        RejectionReason = Guard.AgainstNullOrWhiteSpace(reason);
    }
}
