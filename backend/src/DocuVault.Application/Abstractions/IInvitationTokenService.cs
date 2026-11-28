using DocuVault.Application.Invitations;

namespace DocuVault.Application.Abstractions;

public interface IInvitationTokenService
{
    GeneratedInvitationToken Generate();

    string HashOf(string token);
}
