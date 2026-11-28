import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { pageParams } from '../../../common/page-params.util';
import { PagePosition } from '../../../common/page-position.model';
import { environment } from '../../../environment/environment';
import { CreatedItem } from '../models/created-item.model';
import { FolderContents } from '../models/folder-contents.model';
import { FolderNode } from '../models/folder-node.model';

@Injectable({ providedIn: 'root' })
export class FolderApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/folders`;

  getContents(folderId: string | null, position: PagePosition): Observable<FolderContents> {
    const params = pageParams(position, folderId ? new HttpParams().set('folderId', folderId) : new HttpParams());

    return this.http.get<FolderContents>(`${this.baseUrl}/contents`, { params });
  }

  getTree(): Observable<FolderNode[]> {
    return this.http.get<FolderNode[]>(`${this.baseUrl}/tree`);
  }

  create(name: string, parentFolderId: string | null): Observable<CreatedItem> {
    return this.http.post<CreatedItem>(this.baseUrl, { name, parentFolderId });
  }

  move(folderId: string, parentFolderId: string | null): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${folderId}/parent`, { parentFolderId });
  }

  delete(folderId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${folderId}`);
  }
}
