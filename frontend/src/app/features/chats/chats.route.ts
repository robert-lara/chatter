import { Routes } from '@angular/router';

export const chatsRoutes: Routes = [
  {
    path: '',
    title: 'Chats - Chatter',
    loadComponent: () =>
      import('./pages/chat-list-page.component').then((module) => module.ChatListPageComponent),
  },
  {
    path: ':chatId',
    title: 'Chat - Chatter',
    loadComponent: () =>
      import('./pages/chat-page.component').then((module) => module.ChatPageComponent),
  },
];
