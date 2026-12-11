import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { TokenService } from '../../features/auth/services/token.service';
import { guestGuard } from './guest.guard';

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

describe('guestGuard', () => {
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

  function runGuard() {
    return TestBed.runInInjectionContext(() => guestGuard({} as never, {} as never));
  }

  it('allows anonymous users', () => {
    expect(runGuard()).toBe(true);
  });

  it('redirects an authenticated business owner to the business dashboard', () => {
    tokenService.saveTokens({
      accessToken: accessToken('BusinessOwner'),
      refreshToken: 'refresh',
    });

    expect(router.serializeUrl(runGuard() as never)).toBe('/business/dashboard');
  });

  it('redirects other authenticated users to the home page', () => {
    tokenService.saveTokens({ accessToken: accessToken('User'), refreshToken: 'refresh' });

    expect(router.serializeUrl(runGuard() as never)).toBe('/');
  });
});
