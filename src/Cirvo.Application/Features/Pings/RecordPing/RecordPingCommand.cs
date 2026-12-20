using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Pings;

public sealed record RecordPingCommand(string Message) : ICommand<Guid>, IIdempotentCommand;
