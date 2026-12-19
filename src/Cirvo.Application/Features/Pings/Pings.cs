using Cirvo.Application.Behaviors;
using Cirvo.Application.Integration;
using Cirvo.Application.Messaging;
using Cirvo.Application.Persistence;
using Cirvo.Domain.Pings;
using Cirvo.Domain.Primitives;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Pings;

public sealed record PingDto(Guid Id, string Message);

public sealed record PingRecordedIntegrationEvent(Guid PingId, Guid TenantId, string Message) : IntegrationEvent;

public sealed record RecordPingCommand(string Message) : ICommand<Guid>, IIdempotentCommand;

public sealed class RecordPingValidator : AbstractValidator<RecordPingCommand>
{
    public RecordPingValidator() => RuleFor(x => x.Message).NotEmpty().MaximumLength(200);
}

internal sealed class RecordPingHandler(IRepository<PingRecord> repository) : ICommandHandler<RecordPingCommand, Guid>
{
    public Task<Result<Guid>> Handle(RecordPingCommand request, CancellationToken cancellationToken)
    {
        var ping = PingRecord.Create(request.Message);
        repository.Add(ping);
        return Task.FromResult(Result.Success(ping.Id.Value));
    }
}

/// <summary>Domain event → integration event through the transactional outbox (same transaction as the insert).</summary>
internal sealed class PublishPingRecorded(IIntegrationEventPublisher publisher, Context.ITenantContext tenant)
    : IDomainEventHandler<PingRecorded>
{
    public Task Handle(PingRecorded domainEvent, CancellationToken cancellationToken) =>
        publisher.PublishAsync(
            new PingRecordedIntegrationEvent(domainEvent.PingId.Value, tenant.RequireTenantId().Value, domainEvent.Message),
            cancellationToken);
}

public sealed record GetPingQuery(Guid Id) : IQuery<PingDto>;

public interface IPingReadService
{
    Task<PingDto?> FindAsync(Guid id, CancellationToken cancellationToken);
}

internal sealed class GetPingHandler(IPingReadService reads) : IQueryHandler<GetPingQuery, PingDto>
{
    public async Task<Result<PingDto>> Handle(GetPingQuery request, CancellationToken cancellationToken) =>
        await reads.FindAsync(request.Id, cancellationToken) is { } dto
            ? dto
            : Error.NotFound("ping.not_found", "Ping not found.");
}
