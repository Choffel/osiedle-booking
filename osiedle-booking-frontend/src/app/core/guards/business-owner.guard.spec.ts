import { TestBed } from '@angular/core/testing';
import {
  ActivatedRouteSnapshot,
  provideRouter,
  Router,
  RouterStateSnapshot,
  UrlTree,
} from '@angular/router';
import { TokenService } from '../../features/auth/services/token.service';
import { businessOwnerGuard } from './business-owner.guard';

const ROLE_CLAIM = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';

function encode(value: unknown): string {
  return btoa(JSON.stringify(value)).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
}

function accessToken(payload: Record<string, unknown>): string {
  const claims = { exp: Math.floor(Date.now() / 1000) + 60 * 60, ...payload };

  return `${encode({ alg: 'none', typ: 'JWT' })}.${encode(claims)}.signature`;
}

describe('businessOwnerGuard', () => {
  let tokenService: TokenService;
  let router: Router;

  beforeEach(() => {
    localStorage.clear();

    TestBed.configureTestingModule({
      providers: [provideRouter([])],
    });

    tokenService = TestBed.inject(TokenService);
    router = TestBed.inject(Router);
  });

  afterEach(() => {
    localStorage.clear();
  });

  function runGuard(url = '/admin/calendar') {
    return TestBed.runInInjectionContext(() =>
      businessOwnerGuard({} as ActivatedRouteSnapshot, { url } as RouterStateSnapshot),
    );
  }

  function loginWith(payload: Record<string, unknown>): void {
    tokenService.saveTokens({
      accessToken: accessToken(payload),
      refreshToken: 'refresh-token',
    });
  }

  it('redirects anonymous users to login and keeps the return url', () => {
    const result = runGuard('/admin/services');

    expect(result).toBeInstanceOf(UrlTree);

    const tree = result as UrlTree;
    expect(router.serializeUrl(tree).startsWith('/login')).toBe(true);
    expect(tree.queryParams['returnUrl']).toBe('/admin/services');
  });

  it('allows a user whose role claim is BusinessOwner', () => {
    loginWith({ [ROLE_CLAIM]: 'BusinessOwner' });

    expect(runGuard()).toBe(true);
  });

  it('allows a user when BusinessOwner is one of several roles', () => {
    loginWith({ [ROLE_CLAIM]: ['User', 'BusinessOwner'] });

    expect(runGuard()).toBe(true);
  });

  it('reads roles from the short role claim as well', () => {
    loginWith({ role: 'BusinessOwner' });

    expect(runGuard()).toBe(true);
  });

  it('redirects authenticated users without the BusinessOwner role to home', () => {
    loginWith({ [ROLE_CLAIM]: 'User' });

    const result = runGuard();

    expect(result).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(result as UrlTree)).toBe('/');
  });

  it('redirects to login when the access token cannot be decoded', () => {
    tokenService.saveTokens({ accessToken: 'not-a-jwt', refreshToken: 'refresh-token' });

    const result = runGuard('/admin/calendar');

    expect(result).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(result as UrlTree).startsWith('/login')).toBe(true);
  });

  it('redirects to login when the access token has expired', () => {
    loginWith({ [ROLE_CLAIM]: 'BusinessOwner', exp: Math.floor(Date.now() / 1000) - 60 });

    const result = runGuard('/business/dashboard');

    expect(result).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(result as UrlTree).startsWith('/login')).toBe(true);
  });
});
