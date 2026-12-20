using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Scheduling.Entities;

/// <summary>Members a rule applies to when it targets individuals instead of a team/audience.</summary>
public sealed class ScheduleRuleMember : TenantEntity<ScheduleRuleMemberId>
{
    private ScheduleRuleMember()
    {
    }

    public ScheduleRule? Rule { get; private set; }

    public ScheduleRuleId RuleId { get; private set; }

    public MemberId MemberId { get; private set; }

    public static ScheduleRuleMember Add(ScheduleRuleId ruleId, MemberId memberId) => new() { Id = ScheduleRuleMemberId.New(), RuleId = ruleId, MemberId = memberId };
}
