using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Identity;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Domain.Results;
using Cirvo.Domain.Tenancy.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Cirvo.Application.Features.Members;

public sealed class BulkInviteMembersCommandValidator : AbstractValidator<BulkInviteMembersCommand>
{
    public BulkInviteMembersCommandValidator()
    {
        RuleFor(x => x.Phones).NotEmpty().Must(p => p.Count <= 200).WithMessage("Maximum 200 phone numbers per batch.");
        RuleFor(x => x.RoleCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.ExpiresInDays).InclusiveBetween(1, 30);
    }
}
