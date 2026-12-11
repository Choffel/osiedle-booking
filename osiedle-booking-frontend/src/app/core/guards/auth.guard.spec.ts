import { TestBed } from '@angular/core/testing';
import { provideRouter, Router, UrlTree } from '@angular/router';
import { TokenService } from '../../features/auth/services/token.service';
import { authGuard } from './auth.guard';

const ROLE_CLAIM = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';

function encode(value: unknown): string {
  return btoa(JSON.stringify(value)).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
}

function accessToken(payload: Record<string, unknown>): string {
  return `${encode({ alg: 'none', typ: 'JWT' })}.${encode(payload)}.signature`;
}

describe('authGuard', () => {
  let tokenService: TokenService;
  let router: Router;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    tokenService = TestBed.inject(TokenService);
    router = TestBed.inject(Router);
  });

  afterEach(() => {
    localStorage.clear();
  });

  function runGuard(url = '/profile') {
    return TestBed.runInInjectionContext(() =>
      authGuard({} as never, { url } as never),
    );
  }

  it('redirects anonymous users to login and keeps the return url', () => {
    const result = runGuard('/business/dashboard');

    expect(result).toBeInstanceOf(UrlTree);

    const tree = result as UrlTree;
    expect(router.serializeUrl(tree).startsWith('/login')).toBe(true);
    expect(tree.queryParams['returnUrl']).toBe('/business/dashboard');
  });

  it('allows a user with a valid token', () => {
    tokenService.saveTokens({
      accessToken: accessToken({
        [ROLE_CLAIM]: 'User',
        exp: Math.floor(Date.now() / 1000) + 60 * 60,
      }),
      refreshToken: 'refresh',
    });

    expect(runGuard()).toBe(true);
  });
});
