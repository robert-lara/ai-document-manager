using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Documents;
using AiDocumentManager.Infrastructure.Persistence;

namespace AiDocumentManager.Infrastructure.Security;

internal static class DocumentAccessFilter
{
    public static IQueryable<StoredDocument> ReadableBy(
        this IQueryable<StoredDocument> documents,
        AiDocumentManagerDbContext context,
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
