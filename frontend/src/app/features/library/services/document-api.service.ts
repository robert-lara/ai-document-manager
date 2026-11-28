import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environment/environment';
import { UploadPlacement } from '../models/upload-placement.enum';
import { UploadedDocument } from '../models/uploaded-document.model';

@Injectable({ providedIn: 'root' })
export class DocumentApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/documents`;

  upload(file: File, folderId: string | null, placement: UploadPlacement): Observable<UploadedDocument> {
    const form = new FormData();
    form.append('file', file, file.name);
    form.append('placement', placement);

    if (folderId) {
      form.append('folderId', folderId);
    }

    return this.http.post<UploadedDocument>(this.baseUrl, form);
  }

  move(documentId: string, folderId: string | null): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${documentId}/folder`, { folderId });
  }

  delete(documentId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${documentId}`);
  }
}
