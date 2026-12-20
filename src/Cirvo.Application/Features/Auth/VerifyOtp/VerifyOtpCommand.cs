using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Auth;

public sealed record VerifyOtpCommand(
    string PhoneE164,
    string Code) : ICommand<VerifyOtpResult>, IAllowAnonymous, INonTransactional;
