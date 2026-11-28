import { PagedList } from '../../../common/paged-list.model';
import { DocumentSummary } from './document-summary.model';
import { FolderNode } from './folder-node.model';

export interface FolderContents {
  folderId: string | null;
  breadcrumbs: FolderNode[];
  folders: FolderNode[];
  documents: PagedList<DocumentSummary>;
  totalSizeInBytes: number;
}
