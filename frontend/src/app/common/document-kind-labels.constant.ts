import { DocumentKind } from './document-kind.enum';

export const DOCUMENT_KIND_LABELS: Record<DocumentKind, string> = {
  [DocumentKind.Pdf]: 'PDF',
  [DocumentKind.Doc]: 'DOC',
  [DocumentKind.Docx]: 'DOCX',
  [DocumentKind.Markdown]: 'MD',
  [DocumentKind.PlainText]: 'TXT',
  [DocumentKind.Json]: 'JSON',
  [DocumentKind.Csv]: 'CSV',
};
