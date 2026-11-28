using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Security;

namespace AiDocumentManager.Application.Users.ListUsers;

public sealed class ListUsersQueryHandler : IQueryHandler<ListUsersQuery, IReadOnlyList<UserDto>>
{
    private readonly IUserDirectory _directory;
    private readonly AccessGuard _guard;

    public ListUsersQueryHandler(IUserDirectory directory, AccessGuard guard)
    {
        _directory = directory;
        _guard = guard;
    }

    public async Task<IReadOnlyList<UserDto>> HandleAsync(ListUsersQuery query, CancellationToken cancellationToken)
    {
        _guard.RequireAdmin();

        var users = await _directory.ListAsync(cancellationToken);

        return users
            .OrderBy(user => user.Email, StringComparer.Ordinal)
            .Select(user => new UserDto(user.Id, user.Email, user.DisplayName, user.Role, user.IsActive, user.TwoFactorEnabled, user.CreatedAtUtc))
            .ToList();
    }
}
