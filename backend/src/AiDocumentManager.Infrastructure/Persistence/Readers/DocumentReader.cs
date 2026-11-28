using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Documents;
using AiDocumentManager.Application.Paging;
using AiDocumentManager.Domain.Documents;
using AiDocumentManager.Domain.Exceptions;
using AiDocumentManager.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace AiDocumentManager.Infrastructure.Persistence.Readers;

internal sealed class DocumentReader : IDocumentReader
{
    private readonly AiDocumentManagerDbContext _context;
    private readonly ICurrentUser _user;

    public DocumentReader(AiDocumentManagerDbContext context, ICurrentUser user)
    {
        _context = context;
        _user = user;
    }

    public Task<PagedList<DocumentSummaryDto>> ListInFolderAsync(
        Guid? folderId,
        PageRequest page,
        CancellationToken cancellationToken)
    {
        return InFolder(folderId)
            .OrderBy(document => document.Name)
            .ThenBy(document => document.Id)
            .Select(document => new DocumentSummaryDto(
                document.Id,
                document.Name,
                document.Kind,
                document.SizeInBytes,
                document.Summary,
                document.UploadedAtUtc))
            .ToPagedListAsync(page, cancellationToken);
    }

    public async Task<long> TotalSizeInFolderAsync(Guid? folderId, CancellationToken cancellationToken)
    {
        return await InFolder(folderId).SumAsync(document => document.SizeInBytes, cancellationToken);
    }

    public Task<PagedList<SharedDocumentDto>> ListSharedWithMeAsync(PageRequest page, CancellationToken cancellationToken)
    {
        var userId = _user.UserId;

        return (
                from grant in _context.DocumentGrants.AsNoTracking()
                join document in _context.Documents.AsNoTracking() on grant.DocumentId equals document.Id
                join owner in _context.Users.AsNoTracking() on document.OwnerId equals owner.Id
                where grant.UserId == userId && grant.CanView && document.OwnerId != userId
                orderby document.Name, document.Id
                select new SharedDocumentDto(
                    document.Id,
                    document.Name,
                    document.Kind,
                    document.SizeInBytes,
                    grant.CanRead ? document.Summary : string.Empty,
                    document.UploadedAtUtc,
                    owner.Email!,
                    grant.CanRead,
                    grant.CanDelete))
            .ToPagedListAsync(page, cancellationToken);
    }

    public Task<PagedList<AdminDocumentDto>> ListAllAsync(PageRequest page, CancellationToken cancellationToken)
    {
        return (
                from document in _context.Documents.AsNoTracking()
                join owner in _context.Users.AsNoTracking() on document.OwnerId equals owner.Id
                orderby owner.Email, document.Name, document.Id
                select new AdminDocumentDto(
                    document.Id,
                    document.Name,
                    document.Kind,
                    document.SizeInBytes,
                    document.Summary,
                    document.UploadedAtUtc,
                    owner.Id,
                    owner.Email!))
            .ToPagedListAsync(page, cancellationToken);
    }

    public async Task<DocumentTextDto> GetTextAsync(
        Guid documentId,
        int maximumCharacters,
        CancellationToken cancellationToken)
    {
        var text = await _context.Documents
            .AsNoTracking()
            .ReadableBy(_context, _user)
            .Where(document => document.Id == documentId)
            .Select(document => new DocumentTextDto(
                document.Id,
                document.Name,
                document.ExtractedText.Substring(0, maximumCharacters)))
            .FirstOrDefaultAsync(cancellationToken);

        return text ?? throw new DocumentNotFoundException(documentId);
    }

    public async Task<DocumentFileDto> GetFileAsync(Guid documentId, CancellationToken cancellationToken)
    {
        var file = await _context.Documents
            .AsNoTracking()
            .ReadableBy(_context, _user)
            .Where(document => document.Id == documentId)
            .Select(document => new DocumentFileDto(document.Name, document.Kind, document.StorageKey))
            .FirstOrDefaultAsync(cancellationToken);

        return file ?? throw new DocumentNotFoundException(documentId);
    }

    private IQueryable<StoredDocument> InFolder(Guid? folderId)
    {
        return _context.Documents
            .AsNoTracking()
            .Where(document => document.OwnerId == _user.UserId && document.FolderId == folderId);
    }
}
