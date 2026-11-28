namespace AiDocumentManager.Application.Abstractions;

public interface IDocumentSummarizer
{
    Task<string> SummarizeAsync(string fileName, string documentText, CancellationToken cancellationToken);
}
