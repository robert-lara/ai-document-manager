using DocuVault.Domain.Documents;

namespace DocuVault.Application.Search;

public sealed record SearchResultDto(
    Guid DocumentId,
    string Name,
    DocumentKind Kind,
    Guid? FolderId,
    string FolderPath,
    string Snippet);
