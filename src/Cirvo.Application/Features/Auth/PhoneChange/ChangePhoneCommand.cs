using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Auth;

public sealed record ChangePhoneCommand(
    string NewPhoneE164,
    string CurrentPassword,
    string OtpCode) : ICommand, IPlatformScoped, INonTransactional;
