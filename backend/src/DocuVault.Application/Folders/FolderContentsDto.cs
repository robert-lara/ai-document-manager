using DocuVault.Application.Documents;

namespace DocuVault.Application.Folders;

public sealed record FolderContentsDto(
    Guid? FolderId,
    IReadOnlyList<FolderNodeDto> Breadcrumbs,
    IReadOnlyList<FolderNodeDto> Folders,
    IReadOnlyList<DocumentSummaryDto> Documents);
