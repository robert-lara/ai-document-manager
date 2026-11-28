import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthService } from './auth.service';
import { ProblemDetails } from './problem-details.model';

const HTTP_FORBIDDEN = 403;
const SETUP_REQUIRED_TITLE = 'TwoFactorSetupRequired';

export const twoFactorSetupInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  return next(request).pipe(
    catchError((error: unknown) => {
      const setupRequired =
        error instanceof HttpErrorResponse &&
        error.status === HTTP_FORBIDDEN &&
        (error.error as ProblemDetails | null)?.title === SETUP_REQUIRED_TITLE;

      if (setupRequired) {
        auth.restore().subscribe(() => void router.navigate(['/account/security']));
      }

      return throwError(() => error);
    }),
  );
};
