using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Infrastructure.Persistence;

internal sealed class TransactionRunner : ITransactionRunner
{
    private readonly AiDocumentManagerDbContext _context;

    public TransactionRunner(AiDocumentManagerDbContext context)
    {
        _context = context;
    }

    public async Task RunAsync(Func<CancellationToken, Task> work, CancellationToken cancellationToken)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        await work(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
