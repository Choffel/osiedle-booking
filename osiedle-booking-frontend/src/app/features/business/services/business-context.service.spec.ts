import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { TokenService } from '../../auth/services/token.service';
import { UserBusinessDto } from '../models/user-business.dto';
import { ACTIVE_BUSINESS_STORAGE_KEY, BusinessContextService } from './business-context.service';

const BUSINESSES: UserBusinessDto[] = [
  { businessId: 'b1', businessName: 'Studio One' },
  { businessId: 'b2', businessName: 'Studio Two' },
];

function encode(value: unknown): string {
  return btoa(JSON.stringify(value)).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
}

function accessToken(): string {
  return `${encode({ alg: 'none', typ: 'JWT' })}.${encode({
    exp: Math.floor(Date.now() / 1000) + 60 * 60,
  })}.signature`;
}

describe('BusinessContextService', () => {
  let service: BusinessContextService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();

    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });

    const tokenService = TestBed.inject(TokenService);
    tokenService.saveTokens({ accessToken: accessToken(), refreshToken: 'refresh' });

    service = TestBed.inject(BusinessContextService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  it('loads businesses and selects the first one automatically', async () => {
    const result = firstValueFrom(service.loadMyBusinesses());

    const request = httpMock.expectOne('/api/Businesses/my');
    expect(request.request.method).toBe('GET');
    request.flush(BUSINESSES);

    await expect(result).resolves.toEqual(BUSINESSES);
    expect(service.businesses()).toEqual(BUSINESSES);
    expect(service.activeBusinessId()).toBe('b1');
    expect(service.activeBusiness()?.businessName).toBe('Studio One');
    expect(service.hasBusinesses()).toBe(true);
    expect(service.isLoaded()).toBe(true);
    expect(localStorage.getItem(ACTIVE_BUSINESS_STORAGE_KEY)).toBe('b1');
  });

  it('keeps a valid active business after loading', async () => {
    service.selectBusiness('b2');

    const result = firstValueFrom(service.loadMyBusinesses());
    httpMock.expectOne('/api/Businesses/my').flush(BUSINESSES);
    await result;

    expect(service.activeBusinessId()).toBe('b2');
    expect(service.activeBusiness()?.businessName).toBe('Studio Two');
  });

  it('does not issue a second request when the list is already loaded', async () => {
    const first = firstValueFrom(service.loadMyBusinesses());
    httpMock.expectOne('/api/Businesses/my').flush(BUSINESSES);
    await first;

    const second = await firstValueFrom(service.loadMyBusinesses());

    expect(second).toEqual(BUSINESSES);
    httpMock.expectNone('/api/Businesses/my');
  });

  it('shares a single in-flight request between parallel callers', async () => {
    const first = firstValueFrom(service.loadMyBusinesses());
    const second = firstValueFrom(service.loadMyBusinesses());

    httpMock.expectOne('/api/Businesses/my').flush(BUSINESSES);

    await expect(Promise.all([first, second])).resolves.toEqual([BUSINESSES, BUSINESSES]);
  });

  it('reloads the list when forceRefresh is true', async () => {
    const first = firstValueFrom(service.loadMyBusinesses());
    httpMock.expectOne('/api/Businesses/my').flush(BUSINESSES);
    await first;

    const refreshed = firstValueFrom(service.loadMyBusinesses(true));
    httpMock.expectOne('/api/Businesses/my').flush([BUSINESSES[1]]);
    await refreshed;

    expect(service.businesses()).toEqual([BUSINESSES[1]]);
    expect(service.activeBusinessId()).toBe('b2');
  });

  it('resets the active business when the loaded list is empty', async () => {
    service.selectBusiness('b2');

    const result = firstValueFrom(service.loadMyBusinesses());
    httpMock.expectOne('/api/Businesses/my').flush([]);
    await result;

    expect(service.businesses()).toEqual([]);
    expect(service.activeBusinessId()).toBeNull();
    expect(service.activeBusiness()).toBeNull();
    expect(service.hasBusinesses()).toBe(false);
    expect(localStorage.getItem(ACTIVE_BUSINESS_STORAGE_KEY)).toBeNull();
  });

  it('clears state and localStorage', async () => {
    const result = firstValueFrom(service.loadMyBusinesses());
    httpMock.expectOne('/api/Businesses/my').flush(BUSINESSES);
    await result;

    service.clear();

    expect(service.businesses()).toEqual([]);
    expect(service.activeBusinessId()).toBeNull();
    expect(service.isLoaded()).toBe(false);
    expect(localStorage.getItem(ACTIVE_BUSINESS_STORAGE_KEY)).toBeNull();
  });
});
