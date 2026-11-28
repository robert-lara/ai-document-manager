import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environment/environment';
import { SearchResult } from '../models/search-result.model';

@Injectable({ providedIn: 'root' })
export class SearchApiService {
  private readonly http = inject(HttpClient);

  search(text: string): Observable<SearchResult[]> {
    const params = new HttpParams().set('text', text);
    return this.http.get<SearchResult[]>(`${environment.apiBaseUrl}/documents/search`, { params });
  }
}
