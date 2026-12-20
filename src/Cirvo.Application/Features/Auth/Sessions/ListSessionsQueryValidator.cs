using Cirvo.Application.Common.Helpers;
using FluentValidation;

namespace Cirvo.Application.Features.Auth;

public sealed class ListSessionsQueryValidator : AbstractValidator<ListSessionsQuery>
{
    public ListSessionsQueryValidator()
    {
        RuleFor(x => x.Limit).InclusiveBetween(1, CursorCodec.MaxLimit);
        RuleFor(x => x.Cursor)
            .Must(c => CursorCodec.TryDecode(c, out _, out _))
            .When(x => !string.IsNullOrWhiteSpace(x.Cursor))
            .WithMessage("Cursor is not valid.");
    }
}
