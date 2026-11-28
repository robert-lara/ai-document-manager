import { DocumentKind } from '../../../common/document-kind.enum';
import { DocumentProcessingState } from './document-processing-state.enum';

export interface DocumentSummary {
  id: string;
  name: string;
  kind: DocumentKind;
  sizeInBytes: number;
  summary: string;
  uploadedAtUtc: string;
  processingState: DocumentProcessingState;
}
