using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Identity;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Public;

public sealed record SubmitCompanyRegistrationCommand(
    string CompanyName,
    string ApplicantName,
    string PhoneE164,
    string Password,
    string StudentCountBand,
    string TermsVersion) : ICommand<Guid>, IAllowAnonymous;
