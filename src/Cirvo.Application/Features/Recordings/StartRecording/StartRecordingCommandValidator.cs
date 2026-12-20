using FluentValidation;

namespace Cirvo.Application.Features.Recordings;

public sealed class StartRecordingCommandValidator : AbstractValidator<StartRecordingCommand>
{
    public StartRecordingCommandValidator()
    {
        RuleFor(x => x.RoomId.Value).NotEmpty();
    }
}
