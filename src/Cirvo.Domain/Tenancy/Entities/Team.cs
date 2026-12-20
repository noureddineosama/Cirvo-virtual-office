using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Tenancy.Entities;

/// <summary>A cohort (Frontend, Backend, UI/UX…).</summary>
public sealed class Team : TenantAggregate<TeamId>
{
    private Team()
    {
    }

    private readonly List<TeamMember> _members = [];

    public IReadOnlyCollection<TeamMember> Members => _members;

    private readonly List<MentorAssignment> _mentorAssignments = [];

    public IReadOnlyCollection<MentorAssignment> MentorAssignments => _mentorAssignments;

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public DateTimeOffset? ArchivedAt { get; private set; }

    public static Team Create(string name, string? description) => new()
    {
        Id = TeamId.New(),
        Name = Guard.AgainstNullOrWhiteSpace(name),
        Description = description,
    };

    public void Update(string name, string? description)
    {
        Name = Guard.AgainstNullOrWhiteSpace(name);
        Description = description;
    }

    public void Archive(DateTimeOffset now) => ArchivedAt ??= now;
}
