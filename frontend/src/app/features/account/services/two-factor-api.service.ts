import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environment/environment';
import { RecoveryCodes } from '../models/recovery-codes.model';
import { TwoFactorSetup } from '../models/two-factor-setup.model';
import { TwoFactorStatus } from '../models/two-factor-status.model';

@Injectable({ providedIn: 'root' })
export class TwoFactorApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/account/two-factor`;

  status(): Observable<TwoFactorStatus> {
    return this.http.get<TwoFactorStatus>(this.baseUrl);
  }

  setup(): Observable<TwoFactorSetup> {
    return this.http.post<TwoFactorSetup>(`${this.baseUrl}/setup`, {});
  }

  enable(code: string): Observable<RecoveryCodes> {
    return this.http.post<RecoveryCodes>(`${this.baseUrl}/enable`, { code });
  }

  disable(): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/disable`, {});
  }

  newRecoveryCodes(): Observable<RecoveryCodes> {
    return this.http.post<RecoveryCodes>(`${this.baseUrl}/recovery-codes`, {});
  }
}
