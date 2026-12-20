using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Platform;

public sealed class ListRegistrationsQueryValidator : AbstractValidator<ListRegistrationsQuery>
{
    public ListRegistrationsQueryValidator()
    {
        RuleFor(x => x.Limit).InclusiveBetween(1, CursorCodec.MaxLimit);
        RuleFor(x => x.Cursor)
            .Must(c => CursorCodec.TryDecode(c, out _, out _))
            .When(x => !string.IsNullOrWhiteSpace(x.Cursor));
    }
}
