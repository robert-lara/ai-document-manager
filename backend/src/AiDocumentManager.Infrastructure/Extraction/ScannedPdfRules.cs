namespace AiDocumentManager.Infrastructure.Extraction;

internal static class ScannedPdfRules
{
    public const int MinimumTextCharacters = 40;
    public const int MaximumPdfBytes = 30 * 1024 * 1024;
}
