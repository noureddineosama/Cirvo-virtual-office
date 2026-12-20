using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Public;

public sealed class SubmitContactLeadCommandValidator : AbstractValidator<SubmitContactLeadCommand>
{
    public SubmitContactLeadCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.PhoneE164).NotEmpty().MaximumLength(32);
        RuleFor(x => x.Message).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
    }
}
