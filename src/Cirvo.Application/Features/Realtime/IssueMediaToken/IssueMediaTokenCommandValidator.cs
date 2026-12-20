using FluentValidation;

namespace Cirvo.Application.Features.Realtime;

public sealed class IssueMediaTokenCommandValidator : AbstractValidator<IssueMediaTokenCommand>
{
    public IssueMediaTokenCommandValidator()
    {
        RuleFor(x => x.RoomId.Value).NotEmpty();
    }
}
