using System.Collections.Concurrent;
using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Api.Tests.Support;

public sealed class CapturingInvitationEmailSender : IInvitationEmailSender
{
    private readonly ConcurrentDictionary<string, List<string>> _tokens = new();

    public Task<bool> SendAsync(string toEmail, string token, DateTime expiresAtUtc, CancellationToken cancellationToken)
    {
        _tokens.AddOrUpdate(toEmail, _ => [token], (_, sent) => [.. sent, token]);

        return Task.FromResult(false);
    }

    public string LatestTokenFor(string email)
    {
        return _tokens[email][^1];
    }

    public int CountFor(string email)
    {
        return _tokens.TryGetValue(email, out var sent) ? sent.Count : 0;
    }
}
