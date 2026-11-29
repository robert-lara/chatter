import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const adminGuard: CanActivateFn = async () => {
  const authService = inject(AuthService);
  await authService.load();

  return authService.isAdmin() ? true : inject(Router).createUrlTree(['/chats']);
};
