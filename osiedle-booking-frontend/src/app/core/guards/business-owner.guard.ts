import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { TokenService } from '../../features/auth/services/token.service';

const BUSINESS_OWNER_ROLE = 'BusinessOwner';

/**
 * Пускает в панель управления бизнесом только владельцев бизнеса.
 * Это UX-защита: настоящую проверку прав должен выполнять бекенд.
 */
export const businessOwnerGuard: CanActivateFn = (_route, state) => {
  const tokenService = inject(TokenService);
  const router = inject(Router);

  if (!tokenService.isAuthenticated()) {
    return router.createUrlTree(['/login'], {
      queryParams: { returnUrl: state.url },
    });
  }

  if (tokenService.hasRole(BUSINESS_OWNER_ROLE)) {
    return true;
  }

  return router.createUrlTree(['/']);
};
