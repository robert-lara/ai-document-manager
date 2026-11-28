namespace AiDocumentManager.Infrastructure.Storage;

public sealed class FileStorageOptions
{
    public string ConnectionString { get; set; } = string.Empty;

    public string AccountUrl { get; set; } = string.Empty;

    public string ContainerName { get; set; } = "documents";
}
