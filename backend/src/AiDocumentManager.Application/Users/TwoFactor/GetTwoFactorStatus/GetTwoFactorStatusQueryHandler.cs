using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace AiDocumentManager.Application.Users.TwoFactor.GetTwoFactorStatus;

public sealed class GetTwoFactorStatusQueryHandler : IQueryHandler<GetTwoFactorStatusQuery, TwoFactorStatusDto>
{
    private readonly UserManager<AppUser> _users;
    private readonly ICurrentUser _currentUser;
    private readonly TwoFactorRequirement _requirement;

    public GetTwoFactorStatusQueryHandler(UserManager<AppUser> users, ICurrentUser currentUser, TwoFactorRequirement requirement)
    {
        _users = users;
        _currentUser = currentUser;
        _requirement = requirement;
    }

    public async Task<TwoFactorStatusDto> HandleAsync(GetTwoFactorStatusQuery query, CancellationToken cancellationToken)
    {
        var user = await TwoFactorCodes.FindCurrentAsync(_users, _currentUser);

        return new TwoFactorStatusDto(
            await _users.GetTwoFactorEnabledAsync(user),
            await _users.CountRecoveryCodesAsync(user),
            await _requirement.IsRequiredAsync(cancellationToken));
    }
}
