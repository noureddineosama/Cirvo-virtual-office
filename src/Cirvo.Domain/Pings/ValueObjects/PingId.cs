using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Pings.ValueObjects;

public readonly record struct PingId(Guid Value) : IStronglyTypedId
{
    public static PingId New() => new(Guid.CreateVersion7());
}
