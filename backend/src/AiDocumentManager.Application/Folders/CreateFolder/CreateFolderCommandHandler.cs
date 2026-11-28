using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Placement;
using AiDocumentManager.Domain.Documents;
using AiDocumentManager.Domain.Folders;

namespace AiDocumentManager.Application.Folders.CreateFolder;

public sealed class CreateFolderCommandHandler : ICommandHandler<CreateFolderCommand, Guid>
{
    private readonly IFolderRepository _folders;
    private readonly PlacementGuard _placement;
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _clock;

    public CreateFolderCommandHandler(
        IFolderRepository folders,
        PlacementGuard placement,
        ICurrentUser currentUser,
        TimeProvider clock)
    {
        _folders = folders;
        _placement = placement;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task<Guid> HandleAsync(CreateFolderCommand command, CancellationToken cancellationToken)
    {
        var name = ItemNameRules.Normalize(command.Name);

        await _placement.EnsureFolderExistsAsync(command.ParentFolderId, cancellationToken);
        await _placement.EnsureFolderNameIsAvailableAsync(command.ParentFolderId, name, cancellationToken);

        var folder = Folder.Create(name, command.ParentFolderId, _currentUser.UserId, _clock.GetUtcNow().UtcDateTime);
        await _folders.AddAsync(folder, cancellationToken);

        return folder.Id;
    }
}
