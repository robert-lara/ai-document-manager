namespace AiDocumentManager.Application.Abstractions;

public interface ITransactionRunner
{
    Task RunAsync(Func<CancellationToken, Task> work, CancellationToken cancellationToken);
}
