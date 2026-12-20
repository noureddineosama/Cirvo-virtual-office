namespace Cirvo.Application.Common.Models;

/// <summary>
/// Presence is a transient, Redis-only view ("who is in the office right now"). It is never an attendance fact:
/// the World Server writes it, the API only reads it (roadmap sections 8 and 12b).
/// </summary>
public enum PresenceState
{
    Online,
    Away,
    Offline,
    InMeeting,
    InConversation,
    Available,
}
