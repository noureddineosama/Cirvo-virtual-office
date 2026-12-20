using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Platform;

public sealed class UpsertPlatformSettingCommandValidator : AbstractValidator<UpsertPlatformSettingCommand>
{
    public UpsertPlatformSettingCommandValidator()
    {
        RuleFor(x => x.Key).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Value).NotNull().MaximumLength(2000);
    }
}
