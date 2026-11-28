import { provideHttpClient, withFetch, withInterceptors } from '@angular/common/http';
import { ApplicationConfig, inject, provideAppInitializer, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { appRoutes } from './app.route';
import { AuthService } from './common/auth.service';
import { requestedWithInterceptor } from './common/requested-with.interceptor';
import { twoFactorSetupInterceptor } from './common/two-factor-setup.interceptor';
import { unauthorizedInterceptor } from './common/unauthorized.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideHttpClient(withFetch(), withInterceptors([requestedWithInterceptor, unauthorizedInterceptor, twoFactorSetupInterceptor])),
    provideRouter(appRoutes),
    provideAppInitializer(() => firstValueFrom(inject(AuthService).restore())),
  ],
};
