namespace AiDocumentManager.Infrastructure.Extraction;

internal interface IScannedPdfReader
{
    Task<string> ReadAsync(byte[] pdf, CancellationToken cancellationToken);
}
