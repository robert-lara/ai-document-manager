using AiDocumentManager.Application.Documents;
using AiDocumentManager.Application.Paging;

namespace AiDocumentManager.Application.Folders;

public sealed record FolderContentsDto(
    Guid? FolderId,
    IReadOnlyList<FolderNodeDto> Breadcrumbs,
    IReadOnlyList<FolderNodeDto> Folders,
    PagedList<DocumentSummaryDto> Documents,
    long TotalSizeInBytes);
