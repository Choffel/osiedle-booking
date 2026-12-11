import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { TokenService } from '../../features/auth/services/token.service';

export const BUSINESS_OWNER_ROLE = 'BusinessOwner';

/**
 * Фабрика ролевых гардов: пускает только пользователей с одной из ролей.
 * Это UX-защита — настоящую проверку прав всё равно выполняет бекенд.
 */
export function roleGuard(...allowedRoles: string[]): CanActivateFn {
  return (_route, state) => {
    const tokenService = inject(TokenService);
    const router = inject(Router);

    if (!tokenService.isAuthenticated()) {
      return router.createUrlTree(['/login'], {
        queryParams: { returnUrl: state.url },
      });
    }

    const roles = tokenService.roles();
    if (allowedRoles.some((role) => roles.includes(role))) {
      return true;
    }

    return router.createUrlTree(['/']);
  };
}
