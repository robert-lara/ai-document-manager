import { Routes } from '@angular/router';
import { adminGuard } from './common/admin.guard';
import { authGuard } from './common/auth.guard';

export const appRoutes: Routes = [
  {
    path: 'auth',
    loadChildren: () => import('./features/auth/auth.route').then((module) => module.authRoutes),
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
        path: 'admin',
        canActivate: [adminGuard],
        loadChildren: () => import('./features/admin/admin.route').then((module) => module.adminRoutes),
      },
    ],
  },
  { path: '**', redirectTo: 'library' },
];
