import { Routes } from '@angular/router';

export const accountRoutes: Routes = [
  {
    path: '',
    title: 'Your account - Chatter',
    loadComponent: () => import('./pages/account-page.component').then((module) => module.AccountPageComponent),
  },
];
