using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Auth;

public sealed record LogoutAllCommand : ICommand, IPlatformScoped, INonTransactional;
