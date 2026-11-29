import { Routes } from '@angular/router';

export const flowsRoutes: Routes = [
  {
    path: '',
    title: 'Edit flow - Chatter',
    loadComponent: () =>
      import('./pages/flow-page.component').then((module) => module.FlowPageComponent),
  },
];
