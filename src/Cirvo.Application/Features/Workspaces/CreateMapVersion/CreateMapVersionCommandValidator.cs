using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Workspaces.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

public sealed class CreateMapVersionCommandValidator : AbstractValidator<CreateMapVersionCommand>
{
    public CreateMapVersionCommandValidator()
    {
        RuleFor(x => x.GridWidth).InclusiveBetween(4, 1000);
        RuleFor(x => x.GridHeight).InclusiveBetween(4, 1000);
        RuleFor(x => x.DataJson).NotEmpty().MaximumLength(512_000);
    }
}
