import { DocumentKind } from '../../../common/document-kind.enum';

export interface DocumentSummary {
  id: string;
  name: string;
  kind: DocumentKind;
  sizeInBytes: number;
  summary: string;
  uploadedAtUtc: string;
}
