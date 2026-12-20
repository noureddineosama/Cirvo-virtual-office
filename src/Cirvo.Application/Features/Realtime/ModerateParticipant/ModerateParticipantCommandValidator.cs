using FluentValidation;

namespace Cirvo.Application.Features.Realtime;

public sealed class ModerateParticipantCommandValidator : AbstractValidator<ModerateParticipantCommand>
{
    public ModerateParticipantCommandValidator()
    {
        RuleFor(x => x.RoomId.Value).NotEmpty();
        RuleFor(x => x.TargetParticipantId).NotEmpty();
        RuleFor(x => x.Action).IsInEnum();
        RuleFor(x => x.Reason).MaximumLength(500);
    }
}
