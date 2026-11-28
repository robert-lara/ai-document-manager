namespace AiDocumentManager.Application.Folders.CreateFolder;

public sealed record CreateFolderCommand(string Name, Guid? ParentFolderId);
