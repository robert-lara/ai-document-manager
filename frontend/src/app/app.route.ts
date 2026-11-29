import { Routes } from '@angular/router';
import { adminGuard } from './common/admin.guard';
import { authGuard } from './common/auth.guard';
import { setupGuard } from './common/setup.guard';

export const appRoutes: Routes = [
  {
    path: '',
    canActivateChild: [setupGuard],
    children: [
      {
        path: 'auth',
        loadChildren: () => import('./features/auth/auth.route').then((module) => module.authRoutes),
      },
      {
        path: 'setup',
        loadChildren: () => import('./features/setup/setup.route').then((module) => module.setupRoutes),
      },
      {
        path: '',
        canActivate: [authGuard],
        children: [
          { path: '', pathMatch: 'full', redirectTo: 'library' },
          {
            path: 'library',
            loadChildren: () => import('./features/library/library.route').then((module) => module.libraryRoutes),
          },
          {
            path: 'shared',
            loadChildren: () =>
              import('./features/shared-with-me/shared-with-me.route').then((module) => module.sharedWithMeRoutes),
          },
          {
            path: 'search',
            loadChildren: () => import('./features/search/search.route').then((module) => module.searchRoutes),
          },
          {
            path: 'assistant',
            loadChildren: () => import('./features/assistant/assistant.route').then((module) => module.assistantRoutes),
          },
          {
            path: 'connect',
            loadChildren: () => import('./features/connect/connect.route').then((module) => module.connectRoutes),
          },
          {
            path: 'account',
            loadChildren: () => import('./features/account/account.route').then((module) => module.accountRoutes),
          },
          {
            path: 'admin',
            canActivate: [adminGuard],
            loadChildren: () => import('./features/admin/admin.route').then((module) => module.adminRoutes),
          },
        ],
      },
      { path: '**', redirectTo: 'library' },
    ],
  },
];
