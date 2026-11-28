import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, catchError, map, of, tap } from 'rxjs';
import { environment } from '../environment/environment';
import { SetupStage } from './setup-stage.enum';
import { SetupStatus } from './setup-status.model';

@Injectable({ providedIn: 'root' })
export class SetupApiService {
  private readonly http = inject(HttpClient);
  private readonly setupUrl = `${environment.apiBaseUrl}/setup`;
  private ready = false;

  status(): Observable<SetupStatus> {
    return this.http.get<SetupStatus>(`${this.setupUrl}/status`);
  }

  currentStage(): Observable<SetupStage> {
    if (this.ready) {
      return of(SetupStage.Ready);
    }

    return this.status().pipe(
      map((status) => status.stage),
      catchError(() => of(SetupStage.Ready)),
      tap((stage) => (this.ready = stage === SetupStage.Ready)),
    );
  }
}
