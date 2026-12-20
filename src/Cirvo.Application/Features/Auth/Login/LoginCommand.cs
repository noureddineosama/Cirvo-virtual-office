using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Auth;

public sealed record LoginCommand(
    string PhoneE164,
    string Password,
    string? DeviceFingerprint = null,
    string? DeviceLabel = null,
    string? TermsVersion = null,
    string? PrivacyVersion = null) : ICommand<LoginResult>, IAllowAnonymous, INonTransactional;
