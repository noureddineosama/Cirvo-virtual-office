using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Workspaces.Entities;

/// <summary>One row per room: who may enter and what they may do. Effective access = org policy ∩ room rules ∩ role ∩ link scope.</summary>
public sealed class RoomAccessRule : TenantEntity<RoomAccessRuleId>
{
    private RoomAccessRule()
    {
    }

    public Room? Room { get; private set; }

    public RoomId RoomId { get; private set; }

    public RoomVisibility Visibility { get; private set; } = RoomVisibility.MembersOnly;

    public bool GuestsAllowed { get; private set; }

    public bool AllowMicrophone { get; private set; } = true;

    public bool AllowCamera { get; private set; } = true;

    public bool AllowScreenShare { get; private set; } = true;

    public bool RecordingAllowed { get; private set; }

    public static RoomAccessRule For(RoomId roomId, RoomVisibility visibility) => new()
    {
        Id = RoomAccessRuleId.New(),
        RoomId = roomId,
        Visibility = visibility,
    };

    public void Configure(
        RoomVisibility visibility,
        bool guestsAllowed,
        bool allowMicrophone,
        bool allowCamera,
        bool allowScreenShare,
        bool recordingAllowed)
    {
        Visibility = visibility;
        GuestsAllowed = guestsAllowed;
        AllowMicrophone = allowMicrophone;
        AllowCamera = allowCamera;
        AllowScreenShare = allowScreenShare;
        RecordingAllowed = recordingAllowed;
    }
}
