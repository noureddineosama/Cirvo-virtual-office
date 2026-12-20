using FluentValidation;

namespace Cirvo.Application.Features.Pings;

public sealed class RecordPingValidator : AbstractValidator<RecordPingCommand>
{
    public RecordPingValidator() => RuleFor(x => x.Message).NotEmpty().MaximumLength(200);
}
