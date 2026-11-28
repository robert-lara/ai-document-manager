import { DocumentKind } from '../../../common/document-kind.enum';

export interface SharedDocument {
  id: string;
  name: string;
  kind: DocumentKind;
  sizeInBytes: number;
  summary: string;
  uploadedAtUtc: string;
  ownerEmail: string;
  canRead: boolean;
  canDelete: boolean;
}
