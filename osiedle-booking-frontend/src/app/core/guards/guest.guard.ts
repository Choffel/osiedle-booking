import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { TokenService } from '../../features/auth/services/token.service';
import { BUSINESS_OWNER_ROLE } from './role.guard';

/** Не показывает страницы входа/регистрации уже аутентифицированному пользователю. */
export const guestGuard: CanActivateFn = () => {
  const tokenService = inject(TokenService);
  const router = inject(Router);

  if (!tokenService.isAuthenticated()) {
    return true;
  }

  const target = tokenService.hasRole(BUSINESS_OWNER_ROLE) ? '/business/dashboard' : '/';
  return router.createUrlTree([target]);
};
