import { Routes } from '@angular/router';
import { AcceptInvitationPage } from './pages/accept-invitation.page';
import { ForgotPasswordPage } from './pages/forgot-password.page';
import { LoginPage } from './pages/login.page';
import { ResetPasswordPage } from './pages/reset-password.page';

export const authRoutes: Routes = [
  { path: 'login', component: LoginPage },
  { path: 'accept-invitation', component: AcceptInvitationPage },
  { path: 'forgot-password', component: ForgotPasswordPage },
  { path: 'reset-password', component: ResetPasswordPage },
];
