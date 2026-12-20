namespace Cirvo.Application.Features.Members;

public sealed record BulkInvitationResultDto(
    Guid BatchId,
    int InvitedCount,
    int SkippedCount,
    IReadOnlyList<BulkInvitationRowResultDto> Rows);
