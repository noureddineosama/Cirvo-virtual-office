using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Auth;

public sealed record ResetPasswordCommand(string ResetToken, string NewPassword)
    : ICommand, IAllowAnonymous, INonTransactional;
