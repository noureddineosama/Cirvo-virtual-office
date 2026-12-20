using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Public;

public sealed class SubmitSalesLeadCommandValidator : AbstractValidator<SubmitSalesLeadCommand>
{
    public SubmitSalesLeadCommandValidator()
    {
        RuleFor(x => x.ContactName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.PhoneE164).NotEmpty().MaximumLength(32);
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
        RuleFor(x => x.Notes).MaximumLength(4000).When(x => x.Notes is not null);
    }
}
