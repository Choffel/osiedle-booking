import { Injectable, signal } from '@angular/core';
import { LoginResponse } from '../models/auth.models';

/**
 * .NET отправляет роли с полным URI ClaimTypes.Role, поэтому в JWT ключ такой.
 * Короткий "role" поддерживаем на случай смены сериализации на бекенде.
 */
const ROLE_CLAIM = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';
const SHORT_ROLE_CLAIM = 'role';

interface JwtPayload {
  readonly [claim: string]: unknown;
}

@Injectable({
  providedIn: 'root',
})
export class TokenService {
  private readonly accessTokenKey = 'access_token';
  private readonly refreshTokenKey = 'refresh_token';

  readonly isAuthenticated = signal<boolean>(!!localStorage.getItem(this.accessTokenKey));

  saveTokens(tokens: LoginResponse): void {
    localStorage.setItem(this.accessTokenKey, tokens.accessToken);
    localStorage.setItem(this.refreshTokenKey, tokens.refreshToken);
    this.isAuthenticated.set(true);
  }

  getAccessToken(): string | null {
    return localStorage.getItem(this.accessTokenKey);
  }

  getRefreshToken(): string | null {
    return localStorage.getItem(this.refreshTokenKey);
  }

  getRoles(): readonly string[] {
    const payload = decodeJwtPayload(this.getAccessToken());
    if (!payload) {
      return [];
    }

    const claim = payload[ROLE_CLAIM] ?? payload[SHORT_ROLE_CLAIM];

    if (Array.isArray(claim)) {
      return claim.filter((role): role is string => typeof role === 'string');
    }

    return typeof claim === 'string' ? [claim] : [];
  }

  hasRole(role: string): boolean {
    return this.getRoles().includes(role);
  }

  clearTokens(): void {
    localStorage.removeItem(this.accessTokenKey);
    localStorage.removeItem(this.refreshTokenKey);
    this.isAuthenticated.set(false);
  }
}

function decodeJwtPayload(token: string | null): JwtPayload | null {
  if (!token) {
    return null;
  }

  const payload = token.split('.')[1];
  if (!payload) {
    return null;
  }

  try {
    const base64 = payload.replace(/-/g, '+').replace(/_/g, '/');
    const padded = base64.padEnd(base64.length + ((4 - (base64.length % 4)) % 4), '=');
    const bytes = Uint8Array.from(atob(padded), (char) => char.charCodeAt(0));

    return JSON.parse(new TextDecoder().decode(bytes)) as JwtPayload;
  } catch {
    return null;
  }
}
