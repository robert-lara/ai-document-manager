import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PagedList } from '../../../common/paged-list.model';
import { environment } from '../../../environment/environment';
import { SharedDocument } from '../models/shared-document.model';

@Injectable({ providedIn: 'root' })
export class SharedDocumentApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/documents`;

  list(page: number): Observable<PagedList<SharedDocument>> {
    return this.http.get<PagedList<SharedDocument>>(`${this.baseUrl}/shared`, { params: new HttpParams().set('page', page) });
  }

  delete(documentId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${documentId}`);
  }
}
