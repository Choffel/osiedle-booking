import { HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { BusinessContextService } from '../../features/business/services/business-context.service';
import { catchError, map, of } from 'rxjs';

/**
 * Не пускает во внутренние страницы кабинета без салона.
 * Сначала загружает бизнесы пользователя, затем при их отсутствии
 * отправляет на онбординг создания первого салона.
 */
export const businessRequiredGuard: CanActivateFn = (_route, state) => {
  const businessContextService = inject(BusinessContextService);
  const router = inject(Router);

  return businessContextService.loadMyBusinesses().pipe(
    map(() =>
      businessContextService.hasBusinesses()
        ? true
        : router.createUrlTree(['/business/onboarding']),
    ),
    catchError((error: unknown) =>
      of(
        error instanceof HttpErrorResponse && error.status === 401
          ? router.createUrlTree(['/login'], { queryParams: { returnUrl: state.url } })
          : false,
      ),
    ),
  );
};
