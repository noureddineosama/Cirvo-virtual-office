using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Auth;

public sealed record ChangePasswordCommand(string CurrentPassword, string NewPassword)
    : ICommand, IPlatformScoped, INonTransactional;
