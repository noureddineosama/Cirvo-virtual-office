using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Public;

internal sealed class ListHelpArticlesQueryHandler(IPlatformStore platformStore)
    : IQueryHandler<ListHelpArticlesQuery, CursorPage<HelpArticleDto>>
{
    public async Task<Result<CursorPage<HelpArticleDto>>> Handle(ListHelpArticlesQuery request, CancellationToken cancellationToken)
    {
        var limit = CursorCodec.NormalizeLimit(request.Limit);
        var articles = await platformStore.ListPublishedHelpArticlesAsync(request.Language, request.Category, cancellationToken);

        IEnumerable<Domain.Platform.Entities.HelpArticle> ordered = articles
            .OrderByDescending(a => a.CreatedAt)
            .ThenByDescending(a => a.Id.Value);

        if (CursorCodec.TryDecode(request.Cursor, out var ts, out var id))
        {
            ordered = ordered.Where(a => a.CreatedAt < ts || (a.CreatedAt == ts && a.Id.Value.CompareTo(id) < 0));
        }

        var page = ordered.Take(limit + 1).ToList();
        var hasMore = page.Count > limit;
        var slice = page.Take(limit).ToList();
        var items = slice.Select(a => new HelpArticleDto(a.Id.Value, a.Category, a.Slug, a.Title, a.Body, a.Language, a.ReadCount)).ToList();
        var next = hasMore ? CursorCodec.Encode(slice[^1].CreatedAt, slice[^1].Id.Value) : null;

        return new CursorPage<HelpArticleDto>(items, next);
    }
}
