namespace Cirvo.Api.Contracts.Teams;

public sealed record CreateTeamRequest(string Name, string? Description = null);

public sealed record AddTeamMemberRequest(Guid MemberId);

public sealed record AssignTeamMentorRequest(Guid MentorMemberId);
