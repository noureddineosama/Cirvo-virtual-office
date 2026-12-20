using Cirvo.Domain.Common;
using Cirvo.Domain.Pings.ValueObjects;

namespace Cirvo.Domain.Pings.Events;

public sealed record PingRecorded(PingId PingId, string Message) : DomainEvent;
