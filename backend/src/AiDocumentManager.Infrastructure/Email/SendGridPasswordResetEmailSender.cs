using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Infrastructure.Email;

public sealed class SendGridPasswordResetEmailSender : IPasswordResetEmailSender
{
    private const string Subject = "Reset your AI Document Manager password";

    private readonly SendGridMailClient _mail;

    public SendGridPasswordResetEmailSender(SendGridMailClient mail)
    {
        _mail = mail;
    }

    public async Task SendAsync(string toEmail, string resetLink, CancellationToken cancellationToken)
    {
        var text = $"Someone asked to reset the password for your AI Document Manager account.\n\nChoose a new password here:\n{resetLink}\n\nThe link works once and expires in 2 hours. If you did not ask for this, ignore this email.";

        await _mail.SendAsync(toEmail, Subject, text, cancellationToken);
    }
}
