import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

const ACCOUNT_URL = '/account';

export const authGuard: CanActivateFn = async (_route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (!(await authService.load())) {
    return router.createUrlTree(['/login'], { queryParams: { returnUrl: state.url } });
  }

  const mustSetUpTwoFactor = authService.requiresTwoFactorSetup() && !state.url.startsWith(ACCOUNT_URL);

  return mustSetUpTwoFactor ? router.createUrlTree([ACCOUNT_URL]) : true;
};
