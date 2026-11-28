using System.Threading.Channels;
using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Api.Processing;

internal sealed class DocumentProcessingSignal : IDocumentProcessingSignal
{
    private readonly Channel<bool> _channel = Channel.CreateBounded<bool>(
        new BoundedChannelOptions(1) { FullMode = BoundedChannelFullMode.DropWrite });

    public void Notify()
    {
        _channel.Writer.TryWrite(true);
    }

    public async Task WaitAsync(CancellationToken cancellationToken)
    {
        await _channel.Reader.ReadAsync(cancellationToken);
    }
}
