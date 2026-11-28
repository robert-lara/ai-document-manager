namespace DocuVault.Api.Contracts;

public sealed record CreateFolderRequest(string Name, Guid? ParentFolderId);
