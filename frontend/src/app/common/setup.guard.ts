import { inject } from '@angular/core';
import { CanActivateChildFn, Router } from '@angular/router';
import { map } from 'rxjs';
import { SetupApiService } from './setup-api.service';
import { SetupStage } from './setup-stage.enum';

const ACCEPT_INVITATION_PATH = '/auth/accept-invitation';
const SETUP_PATH = '/setup';
const LOGIN_PATH = '/auth/login';

export const setupGuard: CanActivateChildFn = (_route, state) => {
  const router = inject(Router);
  const path = state.url.split(/[?#]/)[0];

  if (path === ACCEPT_INVITATION_PATH) {
    return true;
  }

  return inject(SetupApiService)
    .currentStage()
    .pipe(
      map((stage) => {
        if (stage === SetupStage.NeedsAdministrator) {
          return path === SETUP_PATH ? true : router.createUrlTree([SETUP_PATH]);
        }

        return path === SETUP_PATH ? router.createUrlTree([LOGIN_PATH]) : true;
      }),
    );
};
