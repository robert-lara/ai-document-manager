using DocuVault.Domain.Documents;

namespace DocuVault.Application.Search;

public sealed record DocumentSearchHit(
    Guid DocumentId,
    string Name,
    DocumentKind Kind,
    Guid? FolderId,
    Guid OwnerId,
    string Snippet);
