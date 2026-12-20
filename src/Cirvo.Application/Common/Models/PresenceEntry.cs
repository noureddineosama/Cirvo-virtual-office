namespace Cirvo.Application.Common.Models;

public sealed record PresenceEntry(Guid UserId, PresenceState State, DateTimeOffset UpdatedAt);
