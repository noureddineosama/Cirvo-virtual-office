namespace Cirvo.Application.Features.Members;

public sealed record BulkInvitationRowResultDto(
    string InputPhone,
    string? NormalizedPhoneE164,
    string Outcome,
    Guid? InvitationId);
