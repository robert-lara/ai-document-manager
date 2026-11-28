namespace DocuVault.Application.Folders;

public sealed record FolderNodeDto(Guid Id, Guid? ParentFolderId, string Name);
