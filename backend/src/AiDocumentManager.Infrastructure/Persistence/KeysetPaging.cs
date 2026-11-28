using System.Linq.Expressions;
using AiDocumentManager.Application.Paging;
using Microsoft.EntityFrameworkCore;

namespace AiDocumentManager.Infrastructure.Persistence;

internal static class KeysetPaging
{
    public static async Task<PagedList<TResult>> ToKeysetPageAsync<TRow, TResult>(
        this IQueryable<TRow> rows,
        Expression<Func<TRow, string>> nameOf,
        Expression<Func<TRow, Guid>> idOf,
        Expression<Func<TRow, TResult>> projection,
        Func<TResult, PageCursor> cursorOf,
        PageRequest page,
        CancellationToken cancellationToken)
    {
        var totalCount = await rows.CountAsync(cancellationToken);
        var cursor = page.Cursor;
        var seek = cursor is null ? rows : rows.Where(Beyond(nameOf, idOf, cursor, page.IsBackwards));
        var ordered = page.IsBackwards
            ? seek.OrderByDescending(nameOf).ThenByDescending(idOf)
            : seek.OrderBy(nameOf).ThenBy(idOf);
        var fetched = await ordered.Take(page.PageSize + 1).Select(projection).ToListAsync(cancellationToken);
        var hasMore = fetched.Count > page.PageSize;
        var items = fetched.Take(page.PageSize).ToList();

        if (page.IsBackwards)
        {
            items.Reverse();
        }

        var hasNext = page.IsBackwards ? cursor is not null : hasMore;
        var hasPrevious = page.IsBackwards ? hasMore : cursor is not null;

        return new PagedList<TResult>(
            items,
            totalCount,
            hasNext && items.Count > 0 ? cursorOf(items[^1]).Encode() : null,
            hasPrevious && items.Count > 0 ? cursorOf(items[0]).Encode() : null);
    }

    private static Expression<Func<TRow, bool>> Beyond<TRow>(
        Expression<Func<TRow, string>> nameOf,
        Expression<Func<TRow, Guid>> idOf,
        PageCursor cursor,
        bool backwards)
    {
        var row = nameOf.Parameters[0];
        var name = nameOf.Body;
        var id = new ParameterSwap(idOf.Parameters[0], row).Visit(idOf.Body);
        var cursorName = Expression.Property(Expression.Constant(cursor), nameof(PageCursor.Name));
        var cursorId = Expression.Property(Expression.Constant(cursor), nameof(PageCursor.Id));
        var zero = Expression.Constant(0);
        var nameComparison = Expression.Call(typeof(string), nameof(string.Compare), null, name, cursorName);
        var idComparison = Expression.Call(id, nameof(Guid.CompareTo), null, cursorId);
        var beyondName = backwards ? Expression.LessThan(nameComparison, zero) : Expression.GreaterThan(nameComparison, zero);
        var beyondId = backwards ? Expression.LessThan(idComparison, zero) : Expression.GreaterThan(idComparison, zero);
        var body = Expression.OrElse(beyondName, Expression.AndAlso(Expression.Equal(name, cursorName), beyondId));

        return Expression.Lambda<Func<TRow, bool>>(body, row);
    }

    private sealed class ParameterSwap(ParameterExpression from, ParameterExpression to) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node)
        {
            return node == from ? to : base.VisitParameter(node);
        }
    }
}
