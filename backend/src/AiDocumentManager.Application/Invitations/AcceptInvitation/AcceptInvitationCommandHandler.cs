using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Users;
using AiDocumentManager.Application.Users.TwoFactor;
using AiDocumentManager.Domain.Exceptions;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace AiDocumentManager.Application.Invitations.AcceptInvitation;

public sealed class AcceptInvitationCommandHandler : ICommandHandler<AcceptInvitationCommand, CurrentUserDto>
{
    private readonly IInvitationRepository _invitations;
    private readonly UserManager<AppUser> _users;
    private readonly IInvitationTokenService _tokens;
    private readonly TwoFactorRequirement _requirement;
    private readonly TimeProvider _clock;

    public AcceptInvitationCommandHandler(
        IInvitationRepository invitations,
        UserManager<AppUser> users,
        IInvitationTokenService tokens,
        TwoFactorRequirement requirement,
        TimeProvider clock)
    {
        _invitations = invitations;
        _users = users;
        _tokens = tokens;
        _requirement = requirement;
        _clock = clock;
    }

    public async Task<CurrentUserDto> HandleAsync(AcceptInvitationCommand command, CancellationToken cancellationToken)
    {
        var now = _clock.GetUtcNow().UtcDateTime;
        var invitation = await _invitations.FindByTokenHashAsync(_tokens.HashOf(command.Token), cancellationToken);

        if (invitation is null || !invitation.IsUsable(now))
        {
            throw new InvalidInvitationException();
        }

        if (await _users.FindByEmailAsync(invitation.Email) is not null)
        {
            throw new DuplicateEmailException(invitation.Email);
        }

        var user = AppUser.Create(invitation.Email, command.DisplayName, now);

        user.EmailConfirmed = true;
        (await _users.CreateAsync(user, command.Password)).ThrowIfFailed();
        (await _users.AddToRoleAsync(user, invitation.Role.ToString())).ThrowIfFailed();
        invitation.MarkAccepted(now);
        await _invitations.UpdateAsync(invitation, cancellationToken);

        return new CurrentUserDto(user.Id, user.Email!, user.DisplayName, invitation.Role, await _requirement.MustSetUpAsync(false, cancellationToken));
    }
}
