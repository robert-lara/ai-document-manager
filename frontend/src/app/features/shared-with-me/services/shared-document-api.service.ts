import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PagedList } from '../../../common/paged-list.model';
import { pageParams } from '../../../common/page-params.util';
import { PagePosition } from '../../../common/page-position.model';
import { environment } from '../../../environment/environment';
import { SharedDocument } from '../models/shared-document.model';

@Injectable({ providedIn: 'root' })
export class SharedDocumentApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/documents`;

  list(position: PagePosition): Observable<PagedList<SharedDocument>> {
    return this.http.get<PagedList<SharedDocument>>(`${this.baseUrl}/shared`, { params: pageParams(position) });
  }

  delete(documentId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${documentId}`);
  }
}
