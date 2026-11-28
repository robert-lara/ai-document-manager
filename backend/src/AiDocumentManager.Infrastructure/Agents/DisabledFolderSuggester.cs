using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Infrastructure.Agents;

internal sealed class DisabledFolderSuggester : IFolderSuggester
{
    private const string RootPath = "/";

    public Task<string> SuggestFolderPathAsync(
        string fileName,
        string documentText,
        IReadOnlyList<string> existingFolderPaths,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(RootPath);
    }
}
