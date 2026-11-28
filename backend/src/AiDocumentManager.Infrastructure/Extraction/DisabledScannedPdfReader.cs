namespace AiDocumentManager.Infrastructure.Extraction;

internal sealed class DisabledScannedPdfReader : IScannedPdfReader
{
    public Task<string> ReadAsync(byte[] pdf, CancellationToken cancellationToken)
    {
        return Task.FromResult(string.Empty);
    }
}
