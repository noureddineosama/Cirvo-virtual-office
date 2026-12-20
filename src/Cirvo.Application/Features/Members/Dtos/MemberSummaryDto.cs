namespace Cirvo.Application.Features.Members;

public sealed record MemberSummaryDto(
    Guid MemberId,
    Guid UserId,
    string FullName,
    string PhoneE164,
    string RoleCode,
    string Status,
    DateTimeOffset? JoinedAt);
