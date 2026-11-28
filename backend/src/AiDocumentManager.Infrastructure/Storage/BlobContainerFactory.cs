using Azure.Identity;
using Azure.Storage.Blobs;

namespace AiDocumentManager.Infrastructure.Storage;

public static class BlobContainerFactory
{
    public static BlobContainerClient Create(FileStorageOptions options, string containerName)
    {
        if (!string.IsNullOrWhiteSpace(options.ConnectionString))
        {
            return new BlobContainerClient(options.ConnectionString, containerName);
        }

        if (string.IsNullOrWhiteSpace(options.AccountUrl))
        {
            throw new InvalidOperationException("FileStorage:AccountUrl is required (FileStorage:ConnectionString is for local Azurite only).");
        }

        var containerUri = new Uri($"{options.AccountUrl.TrimEnd('/')}/{containerName}");

        return new BlobContainerClient(containerUri, new DefaultAzureCredential());
    }
}
