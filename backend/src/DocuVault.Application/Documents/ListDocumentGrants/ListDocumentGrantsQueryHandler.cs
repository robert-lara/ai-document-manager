using DocuVault.Application.Abstractions;
using DocuVault.Application.Security;

namespace DocuVault.Application.Documents.ListDocumentGrants;

public sealed class ListDocumentGrantsQueryHandler
    : IQueryHandler<ListDocumentGrantsQuery, IReadOnlyList<DocumentGrantDto>>
{
    private readonly IDocumentRepository _documents;
    private readonly IDocumentGrantRepository _grants;
    private readonly IUserRepository _users;
    private readonly AccessGuard _guard;

    public ListDocumentGrantsQueryHandler(
        IDocumentRepository documents,
        IDocumentGrantRepository grants,
        IUserRepository users,
        AccessGuard guard)
    {
        _documents = documents;
        _grants = grants;
        _users = users;
        _guard = guard;
    }

    public async Task<IReadOnlyList<DocumentGrantDto>> HandleAsync(
        ListDocumentGrantsQuery query,
        CancellationToken cancellationToken)
    {
        _guard.RequireSystemAdmin();

        var document = await _documents.GetAsync(query.DocumentId, cancellationToken);
        var grants = await _grants.ListForDocumentAsync(document.Id, cancellationToken);
        var users = (await _users.ListAllAsync(cancellationToken)).ToDictionary(user => user.Id);

        return grants
            .Where(grant => users.ContainsKey(grant.UserId))
            .Select(grant => new DocumentGrantDto(
                grant.UserId,
                users[grant.UserId].Email,
                users[grant.UserId].DisplayName,
                grant.CanView,
                grant.CanRead,
                grant.CanDelete))
            .OrderBy(grant => grant.Email, StringComparer.Ordinal)
            .ToList();
    }
}
