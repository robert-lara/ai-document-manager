using AiDocumentManager.Application.Paging;

namespace AiDocumentManager.Application.Folders.GetFolderContents;

public sealed record GetFolderContentsQuery(Guid? FolderId, PageRequest Page);
