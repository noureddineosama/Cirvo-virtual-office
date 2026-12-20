using FluentValidation;

namespace Cirvo.Application.Features.Recordings;

public sealed class GiveRecordingConsentCommandValidator : AbstractValidator<GiveRecordingConsentCommand>
{
    public GiveRecordingConsentCommandValidator()
    {
        RuleFor(x => x.RecordingId.Value).NotEmpty();
        RuleFor(x => x.NoticeVersion).NotEmpty().MaximumLength(64);
    }
}
