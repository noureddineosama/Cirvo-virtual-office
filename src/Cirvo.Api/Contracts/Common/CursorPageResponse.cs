namespace Cirvo.Api.Contracts.Common;

/// <summary>Standard cursor-paginated HTTP response envelope.</summary>
public sealed record CursorPageResponse<T>(IReadOnlyList<T> Items, string? NextCursor);
