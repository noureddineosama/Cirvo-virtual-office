using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Workspaces.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

public sealed class CreateAccessLinkCommandValidator : AbstractValidator<CreateAccessLinkCommand>
{
    public CreateAccessLinkCommandValidator()
    {
        RuleFor(x => x.ExpiresInMinutes).GreaterThan(0).LessThanOrEqualTo(60 * 24 * 30);
        RuleFor(x => x.ExpiresInMinutes)
            .LessThanOrEqualTo(15)
            .When(x => x.Type == AccessLinkType.PasswordlessAccess)
            .WithMessage("Passwordless access links must expire within 15 minutes.");
        RuleFor(x => x.MaxUses).GreaterThan(0).When(x => x.MaxUses is not null);
    }
}
