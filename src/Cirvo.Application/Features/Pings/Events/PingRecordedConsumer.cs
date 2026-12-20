using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Pings.Entities;

namespace Cirvo.Application.Features.Pings;

/// <summary>
/// Consumes the integration event after the outbox delivered it (exit criterion of Phase 1). Runs with the tenant restored from
/// the message headers and writes an audit entry under row-level security. Idempotent: a redelivery only adds another audit row.
/// </summary>
public sealed class PingRecordedConsumer(IAuditTrail audit, IUnitOfWork unitOfWork) : IIntegrationEventConsumer
{
    public Task Handle(PingRecordedIntegrationEvent message, CancellationToken cancellationToken) =>
        unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                audit.Record(Cirvo.Domain.Enums.AuditCategory.System, "ping.recorded", nameof(PingRecord), message.PingId.ToString());
                await unitOfWork.SaveChangesAsync(ct);
                return true;
            },
            commitWhen: null,
            cancellationToken);
}
