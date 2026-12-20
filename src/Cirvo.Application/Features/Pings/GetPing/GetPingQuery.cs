using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Pings;

public sealed record GetPingQuery(Guid Id) : IQuery<PingDto>;
