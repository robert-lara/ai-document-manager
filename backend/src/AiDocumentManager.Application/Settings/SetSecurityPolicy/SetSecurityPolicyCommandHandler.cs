using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Exceptions;
using AiDocumentManager.Application.Security;
using AiDocumentManager.Application.Users.TwoFactor;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace AiDocumentManager.Application.Settings.SetSecurityPolicy;

public sealed class SetSecurityPolicyCommandHandler : ICommandHandler<SetSecurityPolicyCommand, Unit>
{
    private readonly ISecurityPolicyRepository _policies;
    private readonly UserManager<AppUser> _users;
    private readonly ICurrentUser _currentUser;
    private readonly AccessGuard _guard;
    private readonly TimeProvider _clock;

    public SetSecurityPolicyCommandHandler(
        ISecurityPolicyRepository policies,
        UserManager<AppUser> users,
        ICurrentUser currentUser,
        AccessGuard guard,
        TimeProvider clock)
    {
        _policies = policies;
        _users = users;
        _currentUser = currentUser;
        _guard = guard;
        _clock = clock;
    }

    public async Task<Unit> HandleAsync(SetSecurityPolicyCommand command, CancellationToken cancellationToken)
    {
        _guard.RequireSystemAdmin();

        if (command.RequireTwoFactor)
        {
            var admin = await TwoFactorCodes.FindCurrentAsync(_users, _currentUser);

            if (!await _users.GetTwoFactorEnabledAsync(admin))
            {
                throw new RequestValidationException(["Turn on two-factor sign-in for your own account first, on the Security page."]);
            }
        }

        var policy = await _policies.GetAsync(cancellationToken);

        policy.SetRequireTwoFactor(command.RequireTwoFactor, _currentUser.UserId, _clock.GetUtcNow().UtcDateTime);
        await _policies.SaveAsync(policy, cancellationToken);

        return Unit.Value;
    }
}
