namespace AiDocumentManager.Application.Abstractions;

public interface IPasswordResetEmailSender
{
    Task SendAsync(string toEmail, string resetLink, CancellationToken cancellationToken);
}
