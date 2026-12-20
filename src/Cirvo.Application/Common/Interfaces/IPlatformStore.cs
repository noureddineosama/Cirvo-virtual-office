using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Tenancy.Entities;

namespace Cirvo.Application.Common.Interfaces;

public interface IPlatformStore
{
    Task<bool> HasPendingRegistrationForPhoneAsync(string phoneE164, CancellationToken cancellationToken = default);

    void AddRegistration(CompanyRegistrationRequest request);

    Task<CompanyRegistrationRequest?> FindRegistrationByIdAsync(CompanyRegistrationRequestId id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CompanyRegistrationRequest>> ListRegistrationsAsync(RegistrationStatus? status, CancellationToken cancellationToken = default);

    /// <summary>
    /// Atomically provisions an approved organization (14-day trial), first Org Admin user &amp; membership,
    /// default policies, and default workspace/rooms inside a tenant-scoped transaction.
    /// </summary>
    Task<(Organization Organization, User AdminUser)> ProvisionApprovedOrganizationAsync(
        CompanyRegistrationRequest request,
        UserId approvedBy,
        DateTimeOffset now,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Organization>> ListOrganizationsAsync(OrganizationStatus? status, string? search, CancellationToken cancellationToken = default);

    Task<Organization?> FindOrganizationByIdAsync(OrganizationId id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PlatformSetting>> ListSettingsAsync(CancellationToken cancellationToken = default);

    Task<PlatformSetting?> FindSettingAsync(string key, CancellationToken cancellationToken = default);

    void AddSetting(PlatformSetting setting);

    void AddSupportGrant(SupportAccessGrant grant);

    void AddContactLead(ContactLead lead);

    void AddSalesLead(SalesLead lead);

    Task<IReadOnlyList<HelpArticle>> ListPublishedHelpArticlesAsync(string? language, string? category, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
