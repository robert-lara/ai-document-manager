using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Security;

namespace AiDocumentManager.Application.Invitations.RevokeInvitation;

public sealed class RevokeInvitationCommandHandler : ICommandHandler<RevokeInvitationCommand, Unit>
{
    private readonly IInvitationRepository _invitations;
    private readonly AccessGuard _guard;
    private readonly TimeProvider _clock;

    public RevokeInvitationCommandHandler(IInvitationRepository invitations, AccessGuard guard, TimeProvider clock)
    {
        _invitations = invitations;
        _guard = guard;
        _clock = clock;
    }

    public async Task<Unit> HandleAsync(RevokeInvitationCommand command, CancellationToken cancellationToken)
    {
        _guard.RequireAdmin();

        var invitation = await _invitations.GetAsync(command.InvitationId, cancellationToken);

        invitation.Revoke(_clock.GetUtcNow().UtcDateTime);
        await _invitations.UpdateAsync(invitation, cancellationToken);

        return Unit.Value;
    }
}
