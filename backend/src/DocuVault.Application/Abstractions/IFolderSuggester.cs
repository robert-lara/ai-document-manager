namespace DocuVault.Application.Abstractions;

public interface IFolderSuggester
{
    Task<string> SuggestFolderPathAsync(
        string fileName,
        string documentText,
        IReadOnlyList<string> existingFolderPaths,
        CancellationToken cancellationToken);
}
