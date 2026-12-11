import { HttpClient } from '@angular/common/http';
import { Injectable, computed, effect, inject, signal } from '@angular/core';
import { Observable, finalize, of, shareReplay, tap } from 'rxjs';
import { TokenService } from '../../auth/services/token.service';
import { UserBusinessDto } from '../models/user-business.dto';

export const ACTIVE_BUSINESS_STORAGE_KEY = 'barberio_active_business_id';

/**
 * Единый источник правды о салонах текущего пользователя.
 * Хранит список доступных бизнесов и выбранный активный салон.
 */
@Injectable({
  providedIn: 'root',
})
export class BusinessContextService {
  private readonly http = inject(HttpClient);
  private readonly tokenService = inject(TokenService);

  readonly businesses = signal<UserBusinessDto[]>([]);
  readonly activeBusinessId = signal<string | null>(
    localStorage.getItem(ACTIVE_BUSINESS_STORAGE_KEY),
  );
  readonly activeBusiness = computed<UserBusinessDto | null>(() => {
    const activeId = this.activeBusinessId();
    if (!activeId) {
      return null;
    }

    return this.businesses().find((business) => business.businessId === activeId) ?? null;
  });
  readonly hasBusinesses = computed<boolean>(() => this.businesses().length > 0);
  readonly isLoaded = signal<boolean>(false);

  private inFlight: Observable<UserBusinessDto[]> | null = null;
  private requestVersion = 0;

  constructor() {
    effect(() => {
      if (!this.tokenService.isAuthenticated()) {
        this.clear();
      }
    });
  }

  /**
   * Загружает салоны текущего пользователя. Повторные вызовы без forceRefresh
   * берут данные из состояния, а параллельные — из общего in-flight потока.
   */
  loadMyBusinesses(forceRefresh = false): Observable<UserBusinessDto[]> {
    if (this.isLoaded() && !forceRefresh) {
      return of(this.businesses());
    }

    if (this.inFlight) {
      return this.inFlight;
    }

    const requestVersion = ++this.requestVersion;
    const request$ = this.http.get<UserBusinessDto[]>('/api/Businesses/my').pipe(
      tap((businesses) => {
        if (requestVersion === this.requestVersion) {
          this.applyBusinesses(businesses);
        }
      }),
      finalize(() => {
        if (requestVersion === this.requestVersion) {
          this.inFlight = null;
        }
      }),
      shareReplay(1),
    );

    this.inFlight = request$;
    return request$;
  }

  selectBusiness(businessId: string): void {
    this.setActiveBusinessId(businessId);
  }

  clear(): void {
    this.requestVersion += 1;
    this.inFlight = null;
    this.businesses.set([]);
    this.activeBusinessId.set(null);
    this.isLoaded.set(false);
    localStorage.removeItem(ACTIVE_BUSINESS_STORAGE_KEY);
  }

  private applyBusinesses(businesses: UserBusinessDto[]): void {
    this.businesses.set(businesses);

    const currentId = this.activeBusinessId();
    const currentStillExists =
      currentId !== null && businesses.some((business) => business.businessId === currentId);

    if (!currentStillExists) {
      this.setActiveBusinessId(businesses[0]?.businessId ?? null);
    }

    this.isLoaded.set(true);
  }

  private setActiveBusinessId(businessId: string | null): void {
    this.activeBusinessId.set(businessId);

    if (businessId) {
      localStorage.setItem(ACTIVE_BUSINESS_STORAGE_KEY, businessId);
    } else {
      localStorage.removeItem(ACTIVE_BUSINESS_STORAGE_KEY);
    }
  }
}
