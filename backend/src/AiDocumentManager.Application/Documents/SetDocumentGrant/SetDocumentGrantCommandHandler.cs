using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Exceptions;
using AiDocumentManager.Application.Security;
using AiDocumentManager.Domain.Documents;
using AiDocumentManager.Domain.Exceptions;

namespace AiDocumentManager.Application.Documents.SetDocumentGrant;

public sealed class SetDocumentGrantCommandHandler : ICommandHandler<SetDocumentGrantCommand, Unit>
{
    private readonly IDocumentRepository _documents;
    private readonly IUserDirectory _directory;
    private readonly IDocumentGrantRepository _grants;
    private readonly ICurrentUser _currentUser;
    private readonly AccessGuard _guard;
    private readonly TimeProvider _clock;

    public SetDocumentGrantCommandHandler(
        IDocumentRepository documents,
        IUserDirectory directory,
        IDocumentGrantRepository grants,
        ICurrentUser currentUser,
        AccessGuard guard,
        TimeProvider clock)
    {
        _documents = documents;
        _directory = directory;
        _grants = grants;
        _currentUser = currentUser;
        _guard = guard;
        _clock = clock;
    }

    public async Task<Unit> HandleAsync(SetDocumentGrantCommand command, CancellationToken cancellationToken)
    {
        _guard.RequireSystemAdmin();

        var document = await _documents.GetAsync(command.DocumentId, cancellationToken);
        var user = await _directory.FindAsync(command.UserId, cancellationToken) ?? throw new UserNotFoundException(command.UserId);

        if (document.OwnerId == user.Id)
        {
            throw new RequestValidationException(["The owner already has every permission."]);
        }

        var existing = await _grants.FindAsync(document.Id, user.Id, cancellationToken);
        var now = _clock.GetUtcNow().UtcDateTime;
        var nothingGranted = !command.CanView && !command.CanRead && !command.CanDelete;

        if (existing is null && !nothingGranted)
        {
            var grant = DocumentGrant.Create(
                document.Id, user.Id, command.CanView, command.CanRead, command.CanDelete, _currentUser.UserId, now);

            await _grants.AddAsync(grant, cancellationToken);
        }
        else if (existing is not null && nothingGranted)
        {
            await _grants.RemoveAsync(existing, cancellationToken);
        }
        else if (existing is not null)
        {
            existing.Change(command.CanView, command.CanRead, command.CanDelete, _currentUser.UserId, now);
            await _grants.UpdateAsync(existing, cancellationToken);
        }

        return Unit.Value;
    }
}
