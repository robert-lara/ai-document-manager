namespace AiDocumentManager.Application.Abstractions;

public interface IInvitationEmailSender
{
    Task<bool> SendAsync(string toEmail, string token, DateTime expiresAtUtc, CancellationToken cancellationToken);
}
