using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Auth;

public sealed record RefreshTokenCommand : ICommand<LoginResult>, IAllowAnonymous, INonTransactional;
