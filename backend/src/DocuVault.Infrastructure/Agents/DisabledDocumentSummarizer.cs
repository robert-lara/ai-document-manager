using DocuVault.Application.Abstractions;

namespace DocuVault.Infrastructure.Agents;

internal sealed class DisabledDocumentSummarizer : IDocumentSummarizer
{
    public Task<string> SummarizeAsync(string fileName, string documentText, CancellationToken cancellationToken)
    {
        return Task.FromResult(string.Empty);
    }
}
