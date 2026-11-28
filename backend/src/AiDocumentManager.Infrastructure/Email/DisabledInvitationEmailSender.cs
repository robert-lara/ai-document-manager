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
        var link = InvitationLink.Build(_baseUrl.Value, token).Replace("\r", string.Empty).Replace("\n", string.Empty);

        _logger.LogWarning("SendGrid is not configured, so no invitation email was sent. Invitation link: {Link}", link);

        return Task.FromResult(false);
    }
}
