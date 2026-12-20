namespace Cirvo.Application.Common.Models;

/// <summary>Standard cursor-paginated result (<c>{ "items": [...], "nextCursor": "..." }</c>).</summary>
public sealed record CursorPage<T>(IReadOnlyList<T> Items, string? NextCursor);
