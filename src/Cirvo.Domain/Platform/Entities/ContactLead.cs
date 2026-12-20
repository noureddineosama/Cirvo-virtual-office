using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Platform.Entities;

/// <summary>Public "Contact us" form submission.</summary>
public sealed class ContactLead : GlobalEntity<ContactLeadId>
{
    private ContactLead()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string? Organization { get; private set; }

    public string PhoneE164 { get; private set; } = string.Empty;

    public string? Email { get; private set; }

    public string? TeamSizeBand { get; private set; }

    public string Message { get; private set; } = string.Empty;

    public LeadStatus Status { get; private set; }

    public static ContactLead Receive(string name, string? organization, string phoneE164, string? email, string? teamSizeBand, string message) => new()
    {
        Id = ContactLeadId.New(),
        Name = Guard.AgainstNullOrWhiteSpace(name),
        Organization = organization,
        PhoneE164 = Guard.AgainstNullOrWhiteSpace(phoneE164),
        Email = email,
        TeamSizeBand = teamSizeBand,
        Message = Guard.AgainstNullOrWhiteSpace(message),
        Status = LeadStatus.New,
    };
}
