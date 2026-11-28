using AiDocumentManager.Application.Documents;
using AiDocumentManager.Application.Paging;

namespace AiDocumentManager.Application.Abstractions;

public interface IDocumentReader
{
    Task<PagedList<DocumentSummaryDto>> ListInFolderAsync(Guid? folderId, PageRequest page, CancellationToken cancellationToken);

    Task<long> TotalSizeInFolderAsync(Guid? folderId, CancellationToken cancellationToken);

    Task<PagedList<SharedDocumentDto>> ListSharedWithMeAsync(PageRequest page, CancellationToken cancellationToken);

    Task<PagedList<AdminDocumentDto>> ListAllAsync(PageRequest page, CancellationToken cancellationToken);

    Task<DocumentFileDto> GetFileAsync(Guid documentId, CancellationToken cancellationToken);

    Task<DocumentTextDto> GetTextAsync(Guid documentId, int maximumCharacters, CancellationToken cancellationToken);
}
