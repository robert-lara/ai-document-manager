import { environment } from '../environment/environment';

export function documentContentUrl(documentId: string): string {
  return `${environment.apiBaseUrl}/documents/${documentId}/content`;
}
