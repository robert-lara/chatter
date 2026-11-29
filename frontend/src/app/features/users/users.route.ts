import { Routes } from '@angular/router';

export const usersRoutes: Routes = [
  {
    path: '',
    title: 'Users - Chatter',
    loadComponent: () => import('./pages/users-page.component').then((module) => module.UsersPageComponent),
  },
];
