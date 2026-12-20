namespace Cirvo.Application.Features.Public;

public sealed record HelpArticleDto(
    Guid Id,
    string Category,
    string Slug,
    string Title,
    string Body,
    string Language,
    int ReadCount);
