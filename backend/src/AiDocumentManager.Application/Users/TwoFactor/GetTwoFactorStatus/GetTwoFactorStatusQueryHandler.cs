using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace AiDocumentManager.Application.Users.TwoFactor.GetTwoFactorStatus;

public sealed class GetTwoFactorStatusQueryHandler : IQueryHandler<GetTwoFactorStatusQuery, TwoFactorStatusDto>
{
    private readonly UserManager<AppUser> _users;
    private readonly ICurrentUser _currentUser;

    public GetTwoFactorStatusQueryHandler(UserManager<AppUser> users, ICurrentUser currentUser)
    {
        _users = users;
        _currentUser = currentUser;
    }

    public async Task<TwoFactorStatusDto> HandleAsync(GetTwoFactorStatusQuery query, CancellationToken cancellationToken)
    {
        var user = await TwoFactorCodes.FindCurrentAsync(_users, _currentUser);

        return new TwoFactorStatusDto(await _users.GetTwoFactorEnabledAsync(user), await _users.CountRecoveryCodesAsync(user));
    }
}
