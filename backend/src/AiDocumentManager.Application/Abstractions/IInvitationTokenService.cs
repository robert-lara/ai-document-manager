using AiDocumentManager.Application.Invitations;

namespace AiDocumentManager.Application.Abstractions;

public interface IInvitationTokenService
{
    GeneratedInvitationToken Generate();

    string HashOf(string token);
}
