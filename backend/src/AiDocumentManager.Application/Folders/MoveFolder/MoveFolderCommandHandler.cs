using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Placement;
using AiDocumentManager.Domain.Folders;

namespace AiDocumentManager.Application.Folders.MoveFolder;

public sealed class MoveFolderCommandHandler : ICommandHandler<MoveFolderCommand, Unit>
{
    private readonly IFolderRepository _folders;
    private readonly PlacementGuard _placement;

    public MoveFolderCommandHandler(IFolderRepository folders, PlacementGuard placement)
    {
        _folders = folders;
        _placement = placement;
    }

    public async Task<Unit> HandleAsync(MoveFolderCommand command, CancellationToken cancellationToken)
    {
        var folder = await _folders.GetAsync(command.FolderId, cancellationToken);

        if (folder.ParentFolderId == command.NewParentFolderId)
        {
            return Unit.Value;
        }

        await _placement.EnsureFolderExistsAsync(command.NewParentFolderId, cancellationToken);
        await _placement.EnsureFolderNameIsAvailableAsync(command.NewParentFolderId, folder.Name, cancellationToken);

        var hierarchy = new FolderHierarchy(await _folders.ListAllAsync(cancellationToken));
        folder.MoveTo(command.NewParentFolderId, hierarchy);
        await _folders.UpdateAsync(folder, cancellationToken);

        return Unit.Value;
    }
}
