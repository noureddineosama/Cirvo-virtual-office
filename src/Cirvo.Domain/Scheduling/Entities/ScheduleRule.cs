using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Scheduling.Entities;

/// <summary>Identity and ownership of a recurring schedule. The definition lives in versions so past sessions are never rewritten.</summary>
public sealed class ScheduleRule : TenantAggregate<ScheduleRuleId>
{
    private ScheduleRule()
    {
    }

    private readonly List<ScheduleRuleVersion> _versions = [];

    public IReadOnlyCollection<ScheduleRuleVersion> Versions => _versions;

    private readonly List<ScheduleRuleMember> _members = [];

    public IReadOnlyCollection<ScheduleRuleMember> Members => _members;

    public string Name { get; private set; } = string.Empty;

    public ScheduleKind Kind { get; private set; }

    public ScheduleAudience Audience { get; private set; }

    public TeamId? TeamId { get; private set; }

    public WorkspaceId? WorkspaceId { get; private set; }

    public RoomId? RoomId { get; private set; }

    public ScheduleRuleVersionId? CurrentVersionId { get; private set; }

    public DateTimeOffset? EndedAt { get; private set; }

    public static ScheduleRule Create(string name, ScheduleKind kind, ScheduleAudience audience, TeamId? teamId, WorkspaceId? workspaceId = null, RoomId? roomId = null) => new()
    {
        Id = ScheduleRuleId.New(),
        Name = Guard.AgainstNullOrWhiteSpace(name),
        Kind = kind,
        Audience = audience,
        TeamId = teamId,
        WorkspaceId = workspaceId,
        RoomId = roomId,
    };

    public void UpdateDetails(string? name, WorkspaceId? workspaceId, RoomId? roomId)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            Name = name.Trim();
        }

        if (workspaceId is not null)
        {
            WorkspaceId = workspaceId;
        }

        if (roomId is not null)
        {
            RoomId = roomId;
        }
    }

    public void SetCurrentVersion(ScheduleRuleVersionId versionId) => CurrentVersionId = versionId;

    public void End(DateTimeOffset endedAt) => EndedAt = endedAt;
}
