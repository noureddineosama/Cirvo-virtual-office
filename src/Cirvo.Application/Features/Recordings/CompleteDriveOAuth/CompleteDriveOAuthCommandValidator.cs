using FluentValidation;

namespace Cirvo.Application.Features.Recordings;

public sealed class CompleteDriveOAuthCommandValidator : AbstractValidator<CompleteDriveOAuthCommand>
{
    public CompleteDriveOAuthCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(2048);
        RuleFor(x => x.State).NotEmpty().MaximumLength(256);
    }
}
