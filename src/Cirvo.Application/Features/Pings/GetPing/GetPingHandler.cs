using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Pings;

internal sealed class GetPingHandler(IPingReadService reads) : IQueryHandler<GetPingQuery, PingDto>
{
    public async Task<Result<PingDto>> Handle(GetPingQuery request, CancellationToken cancellationToken) =>
        await reads.FindAsync(request.Id, cancellationToken) is { } dto
            ? dto
            : Error.NotFound(ErrorCodes.Ping.NotFound, "Ping not found.");
}
