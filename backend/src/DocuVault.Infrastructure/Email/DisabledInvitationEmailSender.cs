using DocuVault.Application.Abstractions;

namespace DocuVault.Infrastructure.Email;

internal sealed class DisabledInvitationEmailSender : IInvitationEmailSender
{
    public Task<bool> SendAsync(string toEmail, string token, DateTime expiresAtUtc, CancellationToken cancellationToken)
    {
        return Task.FromResult(false);
    }
}
