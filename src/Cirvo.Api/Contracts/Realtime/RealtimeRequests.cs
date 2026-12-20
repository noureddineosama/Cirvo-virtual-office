using Cirvo.Application.Common.Models;

namespace Cirvo.Api.Contracts.Realtime;

public sealed record CreateRealtimeTicketRequest(Guid WorkspaceId);

public sealed record IssueMediaTokenRequest(
    Guid RoomId,
    bool? LinkAllowMicrophone = null,
    bool? LinkAllowCamera = null,
    bool? LinkAllowScreenShare = null);

public sealed record ModerateParticipantRequest(
    Guid RoomId,
    Guid TargetParticipantId,
    ModerationAction Action,
    string? Reason = null);
