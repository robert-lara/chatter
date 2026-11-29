import { Routes } from '@angular/router';
import { adminGuard } from './common/utils/admin.guard';
import { authGuard } from './common/utils/auth.guard';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'chats',
  },
  {
    path: '',
    loadChildren: () => import('./features/auth/auth.route').then((module) => module.authRoutes),
  },
  {
    path: 'chats/:chatId/flow',
    canActivate: [authGuard],
    loadChildren: () => import('./features/flows/flows.route').then((module) => module.flowsRoutes),
  },
  {
    path: 'chats',
    canActivate: [authGuard],
    loadChildren: () => import('./features/chats/chats.route').then((module) => module.chatsRoutes),
  },
  {
    path: 'account',
    canActivate: [authGuard],
    loadChildren: () => import('./features/account/account.route').then((module) => module.accountRoutes),
  },
  {
    path: 'users',
    canActivate: [authGuard, adminGuard],
    loadChildren: () => import('./features/users/users.route').then((module) => module.usersRoutes),
  },
];
