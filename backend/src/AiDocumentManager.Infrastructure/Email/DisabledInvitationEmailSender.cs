using AiDocumentManager.Application.Abstractions;
using Microsoft.Extensions.Logging;

namespace AiDocumentManager.Infrastructure.Email;

internal sealed class DisabledInvitationEmailSender : IInvitationEmailSender
{
    private readonly IPublicBaseUrl _baseUrl;
    private readonly ILogger<DisabledInvitationEmailSender> _logger;

    public DisabledInvitationEmailSender(IPublicBaseUrl baseUrl, ILogger<DisabledInvitationEmailSender> logger)
    {
        _baseUrl = baseUrl;
        _logger = logger;
    }

    public Task<bool> SendAsync(string toEmail, string token, DateTime expiresAtUtc, CancellationToken cancellationToken)
    {
        _logger.LogWarning("SendGrid is not configured, so no invitation email was sent. Invitation link: {Link}", InvitationLink.Build(_baseUrl.Value, token));

        return Task.FromResult(false);
    }
}
