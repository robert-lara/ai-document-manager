using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Users;
using AiDocumentManager.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace AiDocumentManager.Infrastructure.Persistence;

internal sealed class UserDirectory : IUserDirectory
{
    private readonly AiDocumentManagerDbContext _context;
    private readonly TimeProvider _clock;

    public UserDirectory(AiDocumentManagerDbContext context, TimeProvider clock)
    {
        _context = context;
        _clock = clock;
    }

    public async Task<IReadOnlyList<UserSummary>> ListAsync(CancellationToken cancellationToken)
    {
        return ToSummaries(await QueryRows(null).ToListAsync(cancellationToken));
    }

    public async Task<UserSummary?> FindAsync(Guid userId, CancellationToken cancellationToken)
    {
        var rows = await QueryRows(userId).ToListAsync(cancellationToken);

        return ToSummaries(rows).FirstOrDefault();
    }

    public Task<bool> AnyAsync(CancellationToken cancellationToken)
    {
        return _context.Users.AnyAsync(cancellationToken);
    }

    private IQueryable<UserRow> QueryRows(Guid? userId)
    {
        return from user in _context.Users.AsNoTracking()
               where userId == null || user.Id == userId
               join link in _context.UserRoles on user.Id equals link.UserId
               join role in _context.Roles on link.RoleId equals role.Id
               select new UserRow(user.Id, user.Email!, user.DisplayName, role.Name!, user.LockoutEnd, user.CreatedAtUtc);
    }

    private List<UserSummary> ToSummaries(IEnumerable<UserRow> rows)
    {
        var now = _clock.GetUtcNow();

        return rows
            .Select(row => new UserSummary(
                row.Id,
                row.Email,
                row.DisplayName,
                Enum.Parse<UserRole>(row.RoleName),
                row.LockoutEnd is null || row.LockoutEnd <= now,
                row.CreatedAtUtc))
            .ToList();
    }

    private sealed record UserRow(
        Guid Id,
        string Email,
        string DisplayName,
        string RoleName,
        DateTimeOffset? LockoutEnd,
        DateTime CreatedAtUtc);
}
