using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Auth;

public sealed record ForgotPasswordCommand(
    string PhoneE164,
    string? DeviceFingerprint = null) : ICommand, IAllowAnonymous, INonTransactional;
