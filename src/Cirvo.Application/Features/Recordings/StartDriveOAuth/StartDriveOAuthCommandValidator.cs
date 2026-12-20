using FluentValidation;

namespace Cirvo.Application.Features.Recordings;

public sealed class StartDriveOAuthCommandValidator : AbstractValidator<StartDriveOAuthCommand>
{
    public StartDriveOAuthCommandValidator()
    {
        RuleFor(x => x.RedirectUri)
            .NotEmpty()
            .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out var parsed)
                && (parsed.Scheme == Uri.UriSchemeHttps || parsed.IsLoopback))
            .WithMessage("RedirectUri must be an HTTPS or loopback URL.");
    }
}
