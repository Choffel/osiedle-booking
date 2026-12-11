import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router, UrlTree } from '@angular/router';
import { Observable, firstValueFrom, of, throwError } from 'rxjs';
import { BusinessContextService } from '../../features/business/services/business-context.service';
import { businessRequiredGuard } from './business-required.guard';

describe('businessRequiredGuard', () => {
  let router: Router;
  let context: {
    loadMyBusinesses: ReturnType<typeof vi.fn>;
    hasBusinesses: ReturnType<typeof vi.fn>;
  };

  beforeEach(() => {
    context = {
      loadMyBusinesses: vi.fn(),
      hasBusinesses: vi.fn(),
    };

    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        { provide: BusinessContextService, useValue: context },
      ],
    });

    router = TestBed.inject(Router);
  });

  function runGuard(): Observable<boolean | UrlTree> {
    return TestBed.runInInjectionContext(() =>
      businessRequiredGuard({} as never, { url: '/business/dashboard' } as never),
    ) as Observable<boolean | UrlTree>;
  }

  it('allows access when the user has at least one business', async () => {
    context.loadMyBusinesses.mockReturnValue(of([{ businessId: 'b1', businessName: 'Salon' }]));
    context.hasBusinesses.mockReturnValue(true);

    await expect(firstValueFrom(runGuard())).resolves.toBe(true);
  });

  it('redirects to onboarding when the user has no businesses', async () => {
    context.loadMyBusinesses.mockReturnValue(of([]));
    context.hasBusinesses.mockReturnValue(false);

    const result = await firstValueFrom(runGuard());

    expect(result).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(result as UrlTree)).toBe('/business/onboarding');
  });

  it('redirects to login when loading businesses returns 401', async () => {
    context.loadMyBusinesses.mockReturnValue(
      throwError(() => new HttpErrorResponse({ status: 401 })),
    );

    const result = await firstValueFrom(runGuard());

    expect(result).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(result as UrlTree).startsWith('/login')).toBe(true);
  });

  it('cancels navigation on any other loading error', async () => {
    context.loadMyBusinesses.mockReturnValue(
      throwError(() => new HttpErrorResponse({ status: 500 })),
    );

    await expect(firstValueFrom(runGuard())).resolves.toBe(false);
  });
});
