namespace Cirvo.Application.Features.Teams;

public sealed record TeamSummaryDto(
    Guid Id,
    string Name,
    string? Description,
    Guid? ActiveMentorMemberId,
    int ActiveMemberCount,
    DateTimeOffset CreatedAt);
