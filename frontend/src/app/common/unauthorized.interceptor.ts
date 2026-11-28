import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { environment } from '../environment/environment';
import { AuthService } from './auth.service';

const HTTP_UNAUTHORIZED = 401;
const AUTH_PATH = `${environment.apiBaseUrl}/auth/`;

export const unauthorizedInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  return next(request).pipe(
    catchError((error: unknown) => {
      const sessionEnded =
        error instanceof HttpErrorResponse &&
        error.status === HTTP_UNAUTHORIZED &&
        !request.url.startsWith(AUTH_PATH) &&
        auth.currentUser() !== null;

      if (sessionEnded) {
        auth.clear();
        void router.navigate(['/auth/login']);
      }

      return throwError(() => error);
    }),
  );
};
