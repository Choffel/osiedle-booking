import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { BusinessContextService } from '../../business/services/business-context.service';
import { LoginRequest, LoginResponse, RegisterRequest } from '../models/auth.models';
import { TokenService } from './token.service';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly tokenService = inject(TokenService);
  private readonly businessContextService = inject(BusinessContextService);

  readonly isAuthenticated = this.tokenService.isAuthenticated;

  login(payload: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>('/api/Authentication/login', payload).pipe(
      tap((response) => {
        this.tokenService.saveTokens(response);
      }),
    );
  }

  register(payload: RegisterRequest): Observable<string> {
    return this.http.post('/api/Authentication/register', payload, {
      responseType: 'text',
    });
  }

  registerBusiness(payload: RegisterRequest): Observable<string> {
    return this.http.post('/api/Authentication/register-business', payload, {
      responseType: 'text',
    });
  }

  logout(): void {
    this.tokenService.clearTokens();
    this.businessContextService.clear();
  }

  requestBookingOtp(payload: BookingOtpRequestDto): Observable<string> {
    return this.http.post('/api/Authentication/confirm-client-account', payload, {
      responseType: 'text',
    });
  }

  verifyBookingOtp(payload: VerifyOtpRequestDto): Observable<LoginResponse> {
    return this.http.post<LoginResponse>('/api/Authentication/verify-otp', payload).pipe(
      tap((response) => {
        this.tokenService.saveTokens(response);
      }),
    );
  }

  confirmEmail(email: string, token: string): Observable<string> {
    return this.http.post(
      `/api/Authentication/confirm-email`, // оставь свой текущий URL
      { email, token },
      { responseType: 'text' },
    );
  }
}

export interface ApiErrorResponse {
  title?: string;
  status?: number;
  detail?: string;
  code?: string;
}

export interface BookingOtpRequestDto {
  readonly firstName: string;
  readonly lastName: string;
  readonly email: string;
}

export interface VerifyOtpRequestDto {
  readonly email: string;
  readonly code: string;
}

export interface ConfirmEmailPayload {
  readonly email: string;
  readonly token: string;
}
