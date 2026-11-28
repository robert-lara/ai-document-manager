using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Users.TwoFactor;
using AiDocumentManager.Domain.Exceptions;

namespace AiDocumentManager.Application.Users.GetCurrentUser;

public sealed class GetCurrentUserQueryHandler : IQueryHandler<GetCurrentUserQuery, CurrentUserDto>
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserDirectory _directory;
    private readonly TwoFactorRequirement _requirement;

    public GetCurrentUserQueryHandler(ICurrentUser currentUser, IUserDirectory directory, TwoFactorRequirement requirement)
    {
        _currentUser = currentUser;
        _directory = directory;
        _requirement = requirement;
    }

    public async Task<CurrentUserDto> HandleAsync(GetCurrentUserQuery query, CancellationToken cancellationToken)
    {
        var user = await _directory.FindAsync(_currentUser.UserId, cancellationToken)
            ?? throw new UserNotFoundException(_currentUser.UserId);

        return CurrentUserDto.From(user, await _requirement.MustSetUpAsync(user.TwoFactorEnabled, cancellationToken));
    }
}
