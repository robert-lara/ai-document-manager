using AiDocumentManager.Application.Paging;
using Microsoft.EntityFrameworkCore;

namespace AiDocumentManager.Infrastructure.Persistence;

internal static class QueryablePagingExtensions
{
    public static async Task<PagedList<T>> ToPagedListAsync<T>(
        this IQueryable<T> query,
        PageRequest page,
        CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.Skip(page.Skip).Take(page.PageSize).ToListAsync(cancellationToken);

        return new PagedList<T>(items, page.Page, page.PageSize, totalCount);
    }
}
