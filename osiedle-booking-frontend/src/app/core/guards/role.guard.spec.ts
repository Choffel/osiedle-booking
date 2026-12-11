import { TestBed } from '@angular/core/testing';
import { provideRouter, Router, UrlTree } from '@angular/router';
import { TokenService } from '../../features/auth/services/token.service';
import { BUSINESS_OWNER_ROLE, roleGuard } from './role.guard';

const ROLE_CLAIM = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';

function encode(value: unknown): string {
  return btoa(JSON.stringify(value)).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
}

function accessToken(roles: string | string[]): string {
  return `${encode({ alg: 'none', typ: 'JWT' })}.${encode({
    [ROLE_CLAIM]: roles,
    exp: Math.floor(Date.now() / 1000) + 60 * 60,
  })}.signature`;
}

describe('roleGuard', () => {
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

  function runGuard(guard: ReturnType<typeof roleGuard>, url = '/business/dashboard') {
    return TestBed.runInInjectionContext(() => guard({} as never, { url } as never));
  }

  it('redirects anonymous users to login', () => {
    const result = runGuard(roleGuard(BUSINESS_OWNER_ROLE));

    expect(result).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(result as UrlTree).startsWith('/login')).toBe(true);
  });

  it('allows a user with one of the allowed roles', () => {
    tokenService.saveTokens({
      accessToken: accessToken(['User', 'BusinessOwner']),
      refreshToken: 'refresh',
    });

    expect(runGuard(roleGuard(BUSINESS_OWNER_ROLE))).toBe(true);
    expect(runGuard(roleGuard('Admin', 'BusinessOwner'))).toBe(true);
  });

  it('redirects authenticated users without an allowed role to home', () => {
    tokenService.saveTokens({ accessToken: accessToken('User'), refreshToken: 'refresh' });

    const result = runGuard(roleGuard(BUSINESS_OWNER_ROLE));

    expect(result).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(result as UrlTree)).toBe('/');
  });
});
