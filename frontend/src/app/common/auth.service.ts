import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, catchError, of, tap } from 'rxjs';
import { environment } from '../environment/environment';
import { CurrentUser } from './current-user.model';
import { TwoFactorRequired } from './two-factor-required.model';
import { UserRole } from './user-role.enum';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/auth`;
  private readonly user = signal<CurrentUser | null>(null);
  private resolved = false;

  readonly currentUser = this.user.asReadonly();
  readonly isAdmin = computed(() => {
    const role = this.user()?.role;
    return role === UserRole.Admin || role === UserRole.SystemAdmin;
  });
  readonly isSystemAdmin = computed(() => this.user()?.role === UserRole.SystemAdmin);

  restore(): Observable<CurrentUser | null> {
    return this.http.get<CurrentUser>(`${this.baseUrl}/me`).pipe(
      catchError(() => of(null)),
      tap((user) => {
        this.user.set(user);
        this.resolved = true;
      }),
    );
  }

  ensureResolved(): Observable<CurrentUser | null> {
    return this.resolved ? of(this.user()) : this.restore();
  }

  login(email: string, password: string): Observable<CurrentUser | TwoFactorRequired> {
    return this.http.post<CurrentUser | TwoFactorRequired>(`${this.baseUrl}/login`, { email, password }).pipe(
      tap((result) => {
        if (!('requiresTwoFactor' in result)) {
          this.user.set(result);
        }
      }),
    );
  }

  loginTwoFactor(code: string | null, recoveryCode: string | null): Observable<CurrentUser> {
    const body = code ? { code } : { recoveryCode };

    return this.http.post<CurrentUser>(`${this.baseUrl}/login-2fa`, body).pipe(
      tap((user) => this.user.set(user)),
    );
  }

  forgotPassword(email: string): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/forgot-password`, { email });
  }

  resetPassword(email: string, token: string, newPassword: string): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/reset-password`, { email, token, newPassword });
  }

  acceptInvitation(token: string, displayName: string, password: string): Observable<CurrentUser> {
    return this.http.post<CurrentUser>(`${this.baseUrl}/accept-invitation`, { token, displayName, password }).pipe(
      tap((user) => this.user.set(user)),
    );
  }

  logout(): Observable<unknown> {
    return this.http.post(`${this.baseUrl}/logout`, {}).pipe(
      catchError(() => of(null)),
      tap(() => this.clear()),
    );
  }

  clear(): void {
    this.user.set(null);
    this.resolved = true;
  }
}
