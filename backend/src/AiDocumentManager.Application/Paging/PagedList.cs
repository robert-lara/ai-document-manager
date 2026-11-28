namespace AiDocumentManager.Application.Paging;

public sealed record PagedList<T>(IReadOnlyList<T> Items, int TotalCount, string? NextCursor, string? PreviousCursor);
