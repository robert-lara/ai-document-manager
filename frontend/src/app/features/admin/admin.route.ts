import { Routes } from '@angular/router';
import { ActivityPage } from './pages/activity.page';
import { AllDocumentsPage } from './pages/all-documents.page';
import { UsersPage } from './pages/users.page';

export const adminRoutes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'users' },
  { path: 'users', component: UsersPage },
  { path: 'documents', component: AllDocumentsPage },
  { path: 'activity', component: ActivityPage },
];
