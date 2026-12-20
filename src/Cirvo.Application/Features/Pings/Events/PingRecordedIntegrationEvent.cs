using Cirvo.Domain.Common;

namespace Cirvo.Application.Features.Pings;

public sealed record PingRecordedIntegrationEvent(Guid PingId, Guid TenantId, string Message) : IntegrationEvent;
