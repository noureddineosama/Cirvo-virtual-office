using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Auth;

public sealed record LogoutCommand : ICommand, IPlatformScoped, INonTransactional;
