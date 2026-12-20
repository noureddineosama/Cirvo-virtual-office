using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Features.Auth;

public sealed record RevokeSessionCommand(UserSessionId SessionId)
    : ICommand, IPlatformScoped, INonTransactional;
