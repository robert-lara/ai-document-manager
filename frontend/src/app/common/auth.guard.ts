import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { map } from 'rxjs';
import { AuthService } from './auth.service';

const SECURITY_PATH = '/account/security';

export const authGuard: CanActivateFn = (_route, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  return auth.ensureResolved().pipe(
    map((user) => {
      if (!user) {
        return router.createUrlTree(['/auth/login'], { queryParams: { returnUrl: state.url } });
      }

      return user.mustSetUpTwoFactor && !state.url.startsWith(SECURITY_PATH) ? router.createUrlTree([SECURITY_PATH]) : true;
    }),
  );
};
