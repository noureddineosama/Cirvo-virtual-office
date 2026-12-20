using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Identity;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Public;

public sealed class SubmitCompanyRegistrationCommandValidator : AbstractValidator<SubmitCompanyRegistrationCommand>
{
    public SubmitCompanyRegistrationCommandValidator()
    {
        RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ApplicantName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.PhoneE164).NotEmpty().MaximumLength(32);
        RuleFor(x => x.Password)
            .NotEmpty()
            .Must(PasswordPolicy.IsSatisfied)
            .WithMessage($"Password must be at least {PasswordPolicy.MinimumLength} characters.");
        RuleFor(x => x.StudentCountBand).NotEmpty().MaximumLength(50);
        RuleFor(x => x.TermsVersion).NotEmpty().MaximumLength(32);
    }
}
