using System.Collections.Concurrent;
using System.Web;
using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Api.Tests.Support;

public sealed class CapturingPasswordResetEmailSender : IPasswordResetEmailSender
{
    private readonly ConcurrentDictionary<string, string> _links = new();

    public Task SendAsync(string toEmail, string resetLink, CancellationToken cancellationToken)
    {
        _links[toEmail] = resetLink;

        return Task.CompletedTask;
    }

    public bool WasSentTo(string email)
    {
        return _links.ContainsKey(email);
    }

    public string TokenFor(string email)
    {
        return HttpUtility.ParseQueryString(new Uri(_links[email]).Query)["token"]!;
    }
}
