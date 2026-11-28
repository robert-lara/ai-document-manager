using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Infrastructure.Email;

public sealed class SendGridInvitationEmailSender : IInvitationEmailSender
{
    private const string Subject = "You have been invited to AI Document Manager";

    private readonly SendGridMailClient _mail;
    private readonly IPublicBaseUrl _baseUrl;

    public SendGridInvitationEmailSender(SendGridMailClient mail, IPublicBaseUrl baseUrl)
    {
        _mail = mail;
        _baseUrl = baseUrl;
    }

    public Task<bool> SendAsync(string toEmail, string token, DateTime expiresAtUtc, CancellationToken cancellationToken)
    {
        var link = InvitationLink.Build(_baseUrl.Value, token);
        var text = $"You have been invited to AI Document Manager.\n\nChoose a name and a password here:\n{link}\n\nThe link works once and expires on {expiresAtUtc:yyyy-MM-dd} (UTC).";

        return _mail.SendAsync(toEmail, Subject, text, cancellationToken);
    }
}
