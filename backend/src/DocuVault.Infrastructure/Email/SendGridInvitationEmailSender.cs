using System.Net.Http.Json;
using DocuVault.Application.Abstractions;
using Microsoft.Extensions.Logging;

namespace DocuVault.Infrastructure.Email;

public sealed class SendGridInvitationEmailSender : IInvitationEmailSender
{
    public const string SendPath = "https://api.sendgrid.com/v3/mail/send";

    private const string AcceptInvitationPath = "/auth/accept-invitation";
    private const string Subject = "You have been invited to DocuVault";

    private readonly HttpClient _http;
    private readonly SendGridOptions _options;
    private readonly ILogger<SendGridInvitationEmailSender> _logger;

    public SendGridInvitationEmailSender(HttpClient http, SendGridOptions options, ILogger<SendGridInvitationEmailSender> logger)
    {
        _http = http;
        _options = options;
        _logger = logger;
    }

    public async Task<bool> SendAsync(string toEmail, string token, DateTime expiresAtUtc, CancellationToken cancellationToken)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, SendPath)
            {
                Content = JsonContent.Create(BuildPayload(toEmail, token, expiresAtUtc))
            };
            request.Headers.Authorization = new("Bearer", _options.ApiKey);

            using var response = await _http.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                return true;
            }

            _logger.LogWarning("SendGrid rejected the invitation email with status {StatusCode}.", (int)response.StatusCode);

            return false;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            _logger.LogWarning(exception, "The invitation email could not be sent through SendGrid.");

            return false;
        }
    }

    private object BuildPayload(string toEmail, string token, DateTime expiresAtUtc)
    {
        var link = $"{_options.PublicBaseUrl.TrimEnd('/')}{AcceptInvitationPath}?token={Uri.EscapeDataString(token)}";
        var text = $"You have been invited to DocuVault.\n\nChoose a name and a password here:\n{link}\n\nThe link works once and expires on {expiresAtUtc:yyyy-MM-dd} (UTC).";

        return new
        {
            personalizations = new[] { new { to = new[] { new { email = toEmail } } } },
            from = new { email = _options.FromEmail, name = _options.FromName },
            subject = Subject,
            content = new[] { new { type = "text/plain", value = text } }
        };
    }
}
