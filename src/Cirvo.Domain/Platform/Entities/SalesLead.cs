using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Platform.Entities;

/// <summary>"Talk to sales" lead (Institution plan).</summary>
public sealed class SalesLead : GlobalEntity<SalesLeadId>
{
    private SalesLead()
    {
    }

    public OrganizationId? OrganizationId { get; private set; }

    public string ContactName { get; private set; } = string.Empty;

    public string PhoneE164 { get; private set; } = string.Empty;

    public string? Email { get; private set; }

    public string? Notes { get; private set; }

    public LeadStatus Status { get; private set; }

    public static SalesLead Capture(OrganizationId? organizationId, string contactName, string phoneE164, string? email, string? notes) => new()
    {
        Id = SalesLeadId.New(),
        OrganizationId = organizationId,
        ContactName = Guard.AgainstNullOrWhiteSpace(contactName),
        PhoneE164 = Guard.AgainstNullOrWhiteSpace(phoneE164),
        Email = email,
        Notes = notes,
        Status = LeadStatus.New,
    };
}
