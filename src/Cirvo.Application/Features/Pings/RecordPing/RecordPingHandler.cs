using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Pings.Entities;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Pings;

internal sealed class RecordPingHandler(IRepository<PingRecord> repository) : ICommandHandler<RecordPingCommand, Guid>
{
    public Task<Result<Guid>> Handle(RecordPingCommand request, CancellationToken cancellationToken)
    {
        var ping = PingRecord.Create(request.Message);
        repository.Add(ping);
        return Task.FromResult(Result.Success(ping.Id.Value));
    }
}
