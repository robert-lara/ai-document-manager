using AiDocumentManager.Application.Documents;

namespace AiDocumentManager.Application.Abstractions;

public interface IDocumentReader
{
    Task<IReadOnlyList<DocumentSummaryDto>> ListInFolderAsync(Guid? folderId, CancellationToken cancellationToken);

    Task<IReadOnlyList<SharedDocumentDto>> ListSharedWithMeAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<AdminDocumentDto>> ListAllAsync(CancellationToken cancellationToken);

    Task<DocumentFileDto> GetFileAsync(Guid documentId, CancellationToken cancellationToken);

    Task<DocumentTextDto> GetTextAsync(Guid documentId, int maximumCharacters, CancellationToken cancellationToken);
}
