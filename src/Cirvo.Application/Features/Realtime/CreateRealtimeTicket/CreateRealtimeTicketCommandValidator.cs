using FluentValidation;

namespace Cirvo.Application.Features.Realtime;

public sealed class CreateRealtimeTicketCommandValidator : AbstractValidator<CreateRealtimeTicketCommand>
{
    public CreateRealtimeTicketCommandValidator()
    {
        RuleFor(x => x.WorkspaceId.Value).NotEmpty();
    }
}
