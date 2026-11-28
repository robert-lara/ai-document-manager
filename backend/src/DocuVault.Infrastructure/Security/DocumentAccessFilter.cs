using DocuVault.Application.Abstractions;
using DocuVault.Domain.Documents;
using DocuVault.Infrastructure.Persistence;

namespace DocuVault.Infrastructure.Security;

internal static class DocumentAccessFilter
{
    public static IQueryable<StoredDocument> ReadableBy(
        this IQueryable<StoredDocument> documents,
        DocuVaultDbContext context,
        ICurrentUser user)
    {
        if (user.IsAdmin)
        {
            return documents;
        }

        var userId = user.UserId;

        return documents.Where(document =>
            document.OwnerId == userId ||
            context.DocumentGrants.Any(grant =>
                grant.DocumentId == document.Id && grant.UserId == userId && grant.CanRead));
    }
}
