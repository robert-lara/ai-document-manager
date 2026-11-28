import { DocumentKind } from '../../../common/document-kind.enum';

export interface AdminDocument {
  id: string;
  name: string;
  kind: DocumentKind;
  sizeInBytes: number;
  summary: string;
  uploadedAtUtc: string;
  ownerId: string;
  ownerEmail: string;
}
