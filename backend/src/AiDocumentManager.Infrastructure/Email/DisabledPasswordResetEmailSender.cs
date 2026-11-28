using AiDocumentManager.Application.Abstractions;
using Microsoft.Extensions.Logging;

namespace AiDocumentManager.Infrastructure.Email;

internal sealed class DisabledPasswordResetEmailSender : IPasswordResetEmailSender
{
    private readonly ILogger<DisabledPasswordResetEmailSender> _logger;

    public DisabledPasswordResetEmailSender(ILogger<DisabledPasswordResetEmailSender> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(string toEmail, string resetLink, CancellationToken cancellationToken)
    {
        var link = resetLink.Replace("\r", string.Empty).Replace("\n", string.Empty);

        _logger.LogWarning("SendGrid is not configured, so no password reset email was sent. Reset link: {Link}", link);

        return Task.CompletedTask;
    }
}
