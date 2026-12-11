import { TestBed } from '@angular/core/testing';
import { TokenService } from './token.service';

const ROLE_CLAIM = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';

function encode(value: unknown): string {
  return btoa(JSON.stringify(value)).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
}

function accessToken(payload: Record<string, unknown>): string {
  return `${encode({ alg: 'none', typ: 'JWT' })}.${encode(payload)}.signature`;
}

function futureExp(): number {
  return Math.floor(Date.now() / 1000) + 60 * 60;
}

describe('TokenService', () => {
  let tokenService: TokenService;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({});
    tokenService = TestBed.inject(TokenService);
  });

  afterEach(() => {
    localStorage.clear();
  });

  it('decodes roles from the full .NET role claim as a string', () => {
    tokenService.saveTokens({
      accessToken: accessToken({ [ROLE_CLAIM]: 'BusinessOwner', exp: futureExp() }),
      refreshToken: 'refresh',
    });

    expect(tokenService.roles()).toEqual(['BusinessOwner']);
    expect(tokenService.hasRole('BusinessOwner')).toBe(true);
    expect(tokenService.hasRole('User')).toBe(false);
    expect(tokenService.isAuthenticated()).toBe(true);
  });

  it('decodes roles from an array claim', () => {
    tokenService.saveTokens({
      accessToken: accessToken({ [ROLE_CLAIM]: ['User', 'BusinessOwner'], exp: futureExp() }),
      refreshToken: 'refresh',
    });

    expect(tokenService.roles()).toEqual(['User', 'BusinessOwner']);
  });

  it('reads roles from the short role claim', () => {
    tokenService.saveTokens({
      accessToken: accessToken({ role: 'BusinessOwner', exp: futureExp() }),
      refreshToken: 'refresh',
    });

    expect(tokenService.roles()).toEqual(['BusinessOwner']);
  });

  it('treats an expired token as unauthenticated', () => {
    tokenService.saveTokens({
      accessToken: accessToken({
        [ROLE_CLAIM]: 'BusinessOwner',
        exp: Math.floor(Date.now() / 1000) - 60,
      }),
      refreshToken: 'refresh',
    });

    expect(tokenService.isTokenExpired()).toBe(true);
    expect(tokenService.isAuthenticated()).toBe(false);
  });

  it('treats malformed tokens as unauthenticated', () => {
    tokenService.saveTokens({ accessToken: 'not-a-jwt', refreshToken: 'refresh' });

    expect(tokenService.roles()).toEqual([]);
    expect(tokenService.isTokenExpired()).toBe(true);
    expect(tokenService.isAuthenticated()).toBe(false);
  });

  it('clears tokens and state', () => {
    tokenService.saveTokens({
      accessToken: accessToken({ [ROLE_CLAIM]: 'BusinessOwner', exp: futureExp() }),
      refreshToken: 'refresh',
    });

    tokenService.clearTokens();

    expect(tokenService.getAccessToken()).toBeNull();
    expect(tokenService.getRefreshToken()).toBeNull();
    expect(tokenService.isAuthenticated()).toBe(false);
  });
});
