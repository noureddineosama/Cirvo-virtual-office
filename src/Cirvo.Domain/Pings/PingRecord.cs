using Cirvo.Domain.Abstractions;
using Cirvo.Domain.Primitives;

namespace Cirvo.Domain.Pings;

public readonly record struct PingId(Guid Value) : Cirvo.Domain.Identifiers.IStronglyTypedId
{
    public static PingId New() => new(Guid.CreateVersion7());
}

public sealed record PingRecorded(PingId PingId, string Message) : DomainEvent;

/// <summary>Sample tenant-owned aggregate proving the whole pipeline (Phase 1 vertical slice).</summary>
public sealed class PingRecord : AggregateRoot<PingId>, ITenantScoped, IAuditable
{
    private PingRecord(PingId id, string message)
        : base(id) => Message = message;

    private PingRecord()
    {
    }

    public Guid TenantId { get; set; }

    public string Message { get; private set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public Guid? UpdatedBy { get; set; }

    public static PingRecord Create(string message)
    {
        var ping = new PingRecord(PingId.New(), Guard.AgainstNullOrWhiteSpace(message));
        ping.Raise(new PingRecorded(ping.Id, ping.Message));
        return ping;
    }
}
