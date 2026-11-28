namespace AiDocumentManager.Domain.Documents;

public sealed class StoredDocument
{
    public const int MaximumSummaryLength = 1000;

    private StoredDocument()
    {
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public DocumentKind Kind { get; private set; }

    public long SizeInBytes { get; private set; }

    public string StorageKey { get; private set; } = string.Empty;

    public string ExtractedText { get; private set; } = string.Empty;

    public string Summary { get; private set; } = string.Empty;

    public Guid? FolderId { get; private set; }

    public Guid OwnerId { get; private set; }

    public DateTime UploadedAtUtc { get; private set; }

    public static StoredDocument Create(DocumentUpload upload)
    {
        var name = ItemNameRules.Normalize(upload.FileName);

        return new StoredDocument
        {
            Id = upload.Id,
            Name = name,
            Kind = DocumentKindResolver.FromFileName(name),
            SizeInBytes = upload.SizeInBytes,
            StorageKey = upload.StorageKey,
            ExtractedText = upload.ExtractedText,
            Summary = Shorten(upload.Summary.Trim()),
            FolderId = upload.FolderId,
            OwnerId = upload.OwnerId,
            UploadedAtUtc = upload.UploadedAtUtc
        };
    }

    public void MoveTo(Guid? destinationFolderId)
    {
        FolderId = destinationFolderId;
    }

    private static string Shorten(string summary)
    {
        return summary.Length <= MaximumSummaryLength ? summary : summary[..MaximumSummaryLength];
    }
}
