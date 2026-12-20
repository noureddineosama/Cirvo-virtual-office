using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Public;

public sealed record ListHelpArticlesQuery(string? Language = null, string? Category = null, int Limit = CursorCodec.DefaultLimit, string? Cursor = null)
    : IQuery<CursorPage<HelpArticleDto>>, IAllowAnonymous;
