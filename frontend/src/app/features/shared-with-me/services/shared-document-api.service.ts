import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environment/environment';
import { SharedDocument } from '../models/shared-document.model';

@Injectable({ providedIn: 'root' })
export class SharedDocumentApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/documents`;

  list(): Observable<SharedDocument[]> {
    return this.http.get<SharedDocument[]>(`${this.baseUrl}/shared`);
  }

  delete(documentId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${documentId}`);
  }
}
