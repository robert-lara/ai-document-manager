using AiDocumentManager.Application.Documents;

namespace AiDocumentManager.Application.Folders;

public sealed record FolderContentsDto(
    Guid? FolderId,
    IReadOnlyList<FolderNodeDto> Breadcrumbs,
    IReadOnlyList<FolderNodeDto> Folders,
    IReadOnlyList<DocumentSummaryDto> Documents);
