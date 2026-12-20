namespace Cirvo.Application.Features.Workspaces;

public sealed record CreatedAccessLinkDto(
    Guid Id,
    string PlainToken,
    string Type,
    DateTimeOffset ExpiresAt,
    bool HostApprovalRequired);
