using DocuVault.Application.Abstractions;
using DocuVault.Application.Security;

namespace DocuVault.Application.Users.ListUsers;

public sealed class ListUsersQueryHandler : IQueryHandler<ListUsersQuery, IReadOnlyList<UserDto>>
{
    private readonly IUserRepository _users;
    private readonly AccessGuard _guard;

    public ListUsersQueryHandler(IUserRepository users, AccessGuard guard)
    {
        _users = users;
        _guard = guard;
    }

    public async Task<IReadOnlyList<UserDto>> HandleAsync(ListUsersQuery query, CancellationToken cancellationToken)
    {
        _guard.RequireAdmin();

        var users = await _users.ListAllAsync(cancellationToken);

        return users
            .OrderBy(user => user.Email, StringComparer.Ordinal)
            .Select(user => new UserDto(user.Id, user.Email, user.DisplayName, user.Role, user.IsActive, user.CreatedAtUtc))
            .ToList();
    }
}
