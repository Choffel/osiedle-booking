import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { catchError, forkJoin, map, Observable, of } from 'rxjs';
import {
  BusinessDetailsDto,
  BusinessDto,
  BusinessEmployeeDto,
  BusinessServiceCatalogItemDto,
  CreateBusinessRequest,
  CreatedBusinessDto,
  PagedBusinessesResponse,
  PublicBusinessEmployeeDto,
  SalonDetailsDto,
} from '../models/business.dto';
import { MOCK_EMPLOYEE_PHOTOS, MOCK_SALON_PHOTOS } from '../mocks/mock-images';

@Injectable({ providedIn: 'root' })
export class BusinessesService {
  private readonly http = inject(HttpClient);

  getBusinesses(page = 1, pageSize = 3): Observable<PagedBusinessesResponse> {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);

    return this.http.get<PagedBusinessesResponse>('/api/Businesses', { params }).pipe(
      map((response) => ({
        ...response,
        items: response.items.map((business, index) => this.withPhoto(business, index)),
      })),
    );
  }

  createBusiness(payload: CreateBusinessRequest): Observable<CreatedBusinessDto> {
    return this.http.post<CreatedBusinessDto>('/api/Businesses', payload);
  }

  getBusinessById(id: string): Observable<BusinessDetailsDto> {
    return this.http.get<BusinessDetailsDto>(`/api/Businesses/${id}`).pipe(
      map((business) => ({
        ...business,
        photoUrl: business.photoUrl || MOCK_SALON_PHOTOS[0],
      })),
    );
  }

  getBusinessServices(businessId: string): Observable<readonly BusinessServiceCatalogItemDto[]> {
    const params = new HttpParams().set('businessId', businessId);

    return this.http.get<readonly BusinessServiceCatalogItemDto[]>(
      '/api/BookableServices/services',
      { params },
    );
  }

  getPublicEmployees(businessId: string): Observable<readonly PublicBusinessEmployeeDto[]> {
    return this.http.get<readonly PublicBusinessEmployeeDto[]>(
      `/api/Employees/public/${businessId}`,
    );
  }

  getSalonDetails(businessId: string): Observable<SalonDetailsDto> {
    return forkJoin({
      business: this.getBusinessById(businessId),
      services: this.getBusinessServices(businessId).pipe(
        catchError(() => of([] as readonly BusinessServiceCatalogItemDto[])),
      ),
      employees: this.getPublicEmployees(businessId).pipe(
        catchError(() => of([] as readonly PublicBusinessEmployeeDto[])),
      ),
    }).pipe(
      map(({ business, services, employees }) => ({
        ...business,
        id: business.businessId,
        services,
        employees: employees.map((employee, index) => ({
          employeeId: employee.id,
          firstName: employee.firstName,
          lastName: employee.lastName,
          position: employee.position,
          photoUrl: MOCK_EMPLOYEE_PHOTOS[index % MOCK_EMPLOYEE_PHOTOS.length],
        })),
      })),
    );
  }

  private withPhoto(business: BusinessDto, index: number): BusinessDto {
    return {
      ...business,
      photoUrl:
        business.photoUrl || MOCK_SALON_PHOTOS[index % MOCK_SALON_PHOTOS.length],
    };
  }
}
