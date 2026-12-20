using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Recordings.Entities;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Recordings;

/// <summary>
/// Starts a room recording only when: org policy âˆ§ room flag âˆ§ host permission âˆ§ plan entitlement âˆ§ Drive connected all pass.
/// </summary>
internal sealed class StartRecordingCommandHandler(
    IRecordingStore store,
    IEntitlementService entitlements,
    ILiveKitEgressClient egressClient,
    ICurrentUser currentUser,
    IAuditTrail auditTrail,
    TimeProvider clock) : ICommandHandler<StartRecordingCommand, RecordingDto>
{
    public async Task<Result<RecordingDto>> Handle(StartRecordingCommand request, CancellationToken cancellationToken)
    {
        var org = await store.GetCurrentOrganizationAsync(cancellationToken);
        if (org is null || !org.CanCreateContent)
        {
            return Error.Forbidden(ErrorCodes.Organization.CannotCreateContent, "Organization cannot start recordings in its current status.");
        }

        if (!await entitlements.CanAsync(PlanFeatureKeys.RecordingsEnabled, cancellationToken))
        {
            return Error.Forbidden(ErrorCodes.Billing.FeatureNotInPlan, "Recordings are not enabled on your current plan.");
        }

        var storageQuota = await entitlements.CheckQuotaAsync(UsageMeterKey.RecordingStorageGb, 0.1m, cancellationToken);
        if (!storageQuota.Allowed)
        {
            return Error.Forbidden(storageQuota.ErrorCode ?? ErrorCodes.Billing.PlanLimitReached, storageQuota.Message ?? "Recording storage limit reached.");
        }

        var policy = await store.GetOrganizationPolicyAsync(cancellationToken);
        if (policy is null || !policy.RecordingsAllowed)
        {
            return Error.Forbidden(ErrorCodes.Recording.NotAllowed, "Recording is disabled by organization policy.");
        }

        var actor = await store.GetMemberByUserIdAsync(currentUser.UserId!.Value, cancellationToken);
        if (actor is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "User is not an active member of this organization.");
        }

        var roleCode = await store.GetMemberRoleCodeAsync(actor, cancellationToken);
        if (string.Equals(roleCode, "SeniorMentor", StringComparison.Ordinal) && !policy.MentorsMayRecord)
        {
            return Error.Forbidden(ErrorCodes.Recording.NotAllowed, "Organization policy does not allow mentors to start recordings.");
        }

        var (room, rule) = await store.FindRoomWithRuleAsync(request.RoomId, cancellationToken);
        if (room is null || rule is null)
        {
            return Error.NotFound(ErrorCodes.Workspace.RoomNotFound, "Room not found.");
        }

        if (!rule.RecordingAllowed)
        {
            return Error.Forbidden(ErrorCodes.Recording.NotAllowed, "Recording is disabled for this room.");
        }

        var drive = await store.GetDriveConnectionAsync(cancellationToken);
        if (drive is null || drive.Status == DriveConnectionStatus.NotConnected || drive.Status == DriveConnectionStatus.Disconnected)
        {
            return Error.Conflict(ErrorCodes.Recording.DriveDisconnected, "Google Drive must be connected before starting a recording.");
        }

        if (drive.Status == DriveConnectionStatus.Expired)
        {
            return Error.Conflict(ErrorCodes.Recording.DriveExpired, "Google Drive authorization has expired. Please reconnect.");
        }

        var now = clock.GetUtcNow();
        var recording = Recording.Start(request.ScheduledSessionId, room.Id, request.TeamId, actor.Id, now);
        var fileName = $"cirvo-{room.Name.ToLowerInvariant().Replace(' ', '-')}-{now:yyyyMMdd-HHmmss}.mp4";
        var outputKey = $"recordings/{org.Id.Value:N}/{recording.Id.Value:N}.mp4";
        var egressId = await egressClient.StartRoomCompositeEgressAsync(room.Id.Value.ToString("N"), outputKey, cancellationToken);
        recording.AttachEgress(egressId, fileName);

        store.AddRecording(recording);
        auditTrail.Record(
            AuditCategory.Recording,
            "recording.started",
            "Recording",
            recording.Id.Value.ToString(),
            afterJson: System.Text.Json.JsonSerializer.Serialize(new { RoomId = room.Id.Value, EgressId = egressId, FileName = fileName }));

        await store.SaveChangesAsync(cancellationToken);

        return RecordingMapper.ToDto(recording);
    }
}
