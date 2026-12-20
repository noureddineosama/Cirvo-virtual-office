using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Platform.Entities;

/// <summary>Help-center content (decision D-24: table first, CMS later).</summary>
public sealed class HelpArticle : GlobalEntity<HelpArticleId>
{
    private HelpArticle()
    {
    }

    public string Category { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public string Title { get; private set; } = string.Empty;

    public string Body { get; private set; } = string.Empty;

    public string Language { get; private set; } = "en";

    public int ReadCount { get; private set; }

    public HelpArticleStatus Status { get; private set; }

    public static HelpArticle Draft(string category, string slug, string title, string body, string language) => new()
    {
        Id = HelpArticleId.New(),
        Category = Guard.AgainstNullOrWhiteSpace(category),
        Slug = Guard.AgainstNullOrWhiteSpace(slug),
        Title = Guard.AgainstNullOrWhiteSpace(title),
        Body = body,
        Language = language,
        Status = HelpArticleStatus.Draft,
    };
}
