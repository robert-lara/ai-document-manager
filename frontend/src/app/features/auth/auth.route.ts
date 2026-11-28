import { Routes } from '@angular/router';
import { AcceptInvitationPage } from './pages/accept-invitation.page';
import { LoginPage } from './pages/login.page';

export const authRoutes: Routes = [
  { path: 'login', component: LoginPage },
  { path: 'accept-invitation', component: AcceptInvitationPage },
];
