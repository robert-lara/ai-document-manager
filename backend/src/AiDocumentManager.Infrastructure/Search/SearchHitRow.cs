namespace AiDocumentManager.Infrastructure.Search;

internal sealed class SearchHitRow
{
    public Guid DocumentId { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Kind { get; init; } = string.Empty;

    public Guid? FolderId { get; init; }

    public Guid OwnerId { get; init; }

    public string Snippet { get; init; } = string.Empty;

    public double Rank { get; init; }
}
