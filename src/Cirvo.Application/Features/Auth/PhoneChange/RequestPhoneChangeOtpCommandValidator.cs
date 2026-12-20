using FluentValidation;

namespace Cirvo.Application.Features.Auth;

public sealed class RequestPhoneChangeOtpCommandValidator : AbstractValidator<RequestPhoneChangeOtpCommand>
{
    public RequestPhoneChangeOtpCommandValidator()
    {
        RuleFor(x => x.NewPhoneE164).NotEmpty().MaximumLength(32);
        RuleFor(x => x.CurrentPassword).NotEmpty().MaximumLength(128);
    }
}
