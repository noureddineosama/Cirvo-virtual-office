namespace Cirvo.Application.Features.Members;

public sealed record InvitationSummaryDto(
    Guid Id,
    string PhoneE164,
    Guid? TeamId,
    Guid RoleId,
    string Status,
    int ResendCount,
    DateTimeOffset ExpiresAt,
    DateTimeOffset CreatedAt);
