using System.Net.Http.Json;
using Microsoft.Extensions.Logging;

namespace AiDocumentManager.Infrastructure.Email;

public sealed class SendGridMailClient
{
    public const string SendPath = "https://api.sendgrid.com/v3/mail/send";

    private readonly HttpClient _http;
    private readonly SendGridOptions _options;
    private readonly ILogger<SendGridMailClient> _logger;

    public SendGridMailClient(HttpClient http, SendGridOptions options, ILogger<SendGridMailClient> logger)
    {
        _http = http;
        _options = options;
        _logger = logger;
    }

    public async Task<bool> SendAsync(string toEmail, string subject, string text, CancellationToken cancellationToken)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, SendPath)
            {
                Content = JsonContent.Create(BuildPayload(toEmail, subject, text))
            };
            request.Headers.Authorization = new("Bearer", _options.ApiKey);

            using var response = await _http.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                return true;
            }

            _logger.LogWarning("SendGrid rejected the email with status {StatusCode}.", (int)response.StatusCode);

            return false;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            _logger.LogWarning(exception, "The email could not be sent through SendGrid.");

            return false;
        }
    }

    private object BuildPayload(string toEmail, string subject, string text)
    {
        return new
        {
            personalizations = new[] { new { to = new[] { new { email = toEmail } } } },
            from = new { email = _options.FromEmail, name = _options.FromName },
            subject,
            content = new[] { new { type = "text/plain", value = text } }
        };
    }
}
