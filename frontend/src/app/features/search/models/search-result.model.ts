import { DocumentKind } from '../../../common/document-kind.enum';

export interface SearchResult {
  documentId: string;
  name: string;
  kind: DocumentKind;
  folderId: string | null;
  folderPath: string;
  snippet: string;
}
