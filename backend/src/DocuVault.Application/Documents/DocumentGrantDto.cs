namespace DocuVault.Application.Documents;

public sealed record DocumentGrantDto(
    Guid UserId,
    string Email,
    string DisplayName,
    bool CanView,
    bool CanRead,
    bool CanDelete);
