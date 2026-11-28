namespace AiDocumentManager.Infrastructure.Persistence;

internal sealed class PendingFileDeletion
{
    public long Id { get; set; }

    public string StorageKey { get; set; } = string.Empty;

    public DateTime QueuedAtUtc { get; set; }
}
