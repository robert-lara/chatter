import { Routes } from '@angular/router';

export const authRoutes: Routes = [
  {
    path: 'login',
    title: 'Sign in - Chatter',
    loadComponent: () => import('./pages/login-page.component').then((module) => module.LoginPageComponent),
  },
  {
    path: 'forgot-password',
    title: 'Forgot password - Chatter',
    loadComponent: () =>
      import('./pages/forgot-password-page.component').then((module) => module.ForgotPasswordPageComponent),
  },
  {
    path: 'reset-password',
    title: 'Reset password - Chatter',
    loadComponent: () =>
      import('./pages/reset-password-page.component').then((module) => module.ResetPasswordPageComponent),
  },
  {
    path: 'invite/:token',
    title: 'Join - Chatter',
    loadComponent: () =>
      import('./pages/accept-invitation-page.component').then((module) => module.AcceptInvitationPageComponent),
  },
];
