namespace DocuVault.Application.Folders.MoveFolder;

public sealed record MoveFolderCommand(Guid FolderId, Guid? NewParentFolderId);
