namespace AiDocumentManager.Domain.Documents;

public sealed class DocumentGrant
{
    private DocumentGrant()
    {
    }

    public Guid DocumentId { get; private set; }

    public Guid UserId { get; private set; }

    public bool CanView { get; private set; }

    public bool CanRead { get; private set; }

    public bool CanDelete { get; private set; }

    public Guid GrantedByUserId { get; private set; }

    public DateTime GrantedAtUtc { get; private set; }

    public bool GrantsNothing => !CanView && !CanRead && !CanDelete;

    public static DocumentGrant Create(
        Guid documentId,
        Guid userId,
        bool canView,
        bool canRead,
        bool canDelete,
        Guid grantedByUserId,
        DateTime grantedAtUtc)
    {
        return new DocumentGrant
        {
            DocumentId = documentId,
            UserId = userId,
            CanView = canView,
            CanRead = canRead,
            CanDelete = canDelete,
            GrantedByUserId = grantedByUserId,
            GrantedAtUtc = grantedAtUtc
        };
    }

    public void Change(bool canView, bool canRead, bool canDelete, Guid grantedByUserId, DateTime grantedAtUtc)
    {
        CanView = canView;
        CanRead = canRead;
        CanDelete = canDelete;
        GrantedByUserId = grantedByUserId;
        GrantedAtUtc = grantedAtUtc;
    }
}
