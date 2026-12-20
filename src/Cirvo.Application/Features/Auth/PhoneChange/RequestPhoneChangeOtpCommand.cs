using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Auth;

public sealed record RequestPhoneChangeOtpCommand(
    string NewPhoneE164,
    string CurrentPassword) : ICommand, IPlatformScoped, INonTransactional;
