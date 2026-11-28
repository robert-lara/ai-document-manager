using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Documents;
using AiDocumentManager.Domain.Exceptions;

namespace AiDocumentManager.Infrastructure.Extraction;

internal sealed class DocumentTextExtractor : IDocumentTextExtractor
{
    private const string NullCharacter = "\0";

    private readonly IReadOnlyList<ITextExtractionStrategy> _strategies;
    private readonly IScannedPdfReader _scannedPdfReader;

    public DocumentTextExtractor(IEnumerable<ITextExtractionStrategy> strategies, IScannedPdfReader scannedPdfReader)
    {
        _strategies = strategies.ToList();
        _scannedPdfReader = scannedPdfReader;
    }

    public async Task<string> ExtractAsync(DocumentKind kind, Stream content, CancellationToken cancellationToken)
    {
        if (!_strategies.Any(strategy => strategy.Supports(kind)))
        {
            throw new UnsupportedDocumentKindException(kind.ToString());
        }

        var strategy = _strategies.First(candidate => candidate.Supports(kind));
        var text = kind == DocumentKind.Pdf
            ? await ExtractPdfAsync(strategy, content, cancellationToken)
            : await strategy.ExtractAsync(content, cancellationToken);

        return text.Replace(NullCharacter, string.Empty);
    }

    private async Task<string> ExtractPdfAsync(ITextExtractionStrategy strategy, Stream content, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, cancellationToken);
        var bytes = buffer.ToArray();

        var text = await strategy.ExtractAsync(new MemoryStream(bytes), cancellationToken);

        if (text.Count(character => !char.IsWhiteSpace(character)) >= ScannedPdfRules.MinimumTextCharacters)
        {
            return text;
        }

        var transcription = await _scannedPdfReader.ReadAsync(bytes, cancellationToken);

        return string.IsNullOrWhiteSpace(transcription) ? text : transcription;
    }
}
