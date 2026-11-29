import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environment/environment';
import { AppName } from '../models/app-name.model';
import { ConnectedApp } from '../models/connected-app.model';

@Injectable({ providedIn: 'root' })
export class ConnectedAppApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/account/connected-apps`;

  list(): Observable<ConnectedApp[]> {
    return this.http.get<ConnectedApp[]>(this.baseUrl);
  }

  appName(clientId: string): Observable<AppName> {
    return this.http.get<AppName>(`${this.baseUrl}/app-name`, { params: { clientId } });
  }

  disconnect(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${encodeURIComponent(id)}`);
  }
}
