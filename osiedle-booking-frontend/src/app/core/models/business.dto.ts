export interface BusinessLocationDto {
  readonly city: string;
  readonly street: string;
}

export interface BusinessDto {
  readonly businessId: string;
  readonly ownerId: string;
  readonly name: string;
  readonly photoUrl: string;
  readonly raiting: number;
  readonly description: string;
  readonly location: BusinessLocationDto;
}

export interface PagedBusinessesResponse {
  readonly items: readonly BusinessDto[];
  readonly totalCount: number;
  readonly page: number;
  readonly pageSize: number;
  readonly totalPages: number;
  readonly hasNextPage: boolean;
}

/** Ответ GET /api/Businesses/{businessId} */
export interface BusinessDetailsDto {
  readonly businessId: string;
  readonly ownerId: string;
  readonly name: string;
  readonly photoUrl: string;
  readonly description: string;
  readonly location: BusinessLocationDto;
}

/** Ответ GET /api/BookableServices/services?businessId=... */
export interface BusinessServiceItemDto {
  readonly bookableServiceId: string;
  readonly employeeId: string;
  readonly serviceName: string;
  readonly price: number;
  readonly duration: string;
}

/** Ответ GET /api/Employees/public/{businessId} */
export interface PublicEmployeeDto {
  readonly id: string;
  readonly firstName: string;
  readonly lastName: string;
  readonly position: string;
}

/** Сотрудник в том виде, в котором его ждёт UI (id + фото для аватарки). */
export interface BusinessEmployeeDto {
  readonly employeeId: string;
  readonly firstName: string;
  readonly lastName: string;
  readonly position: string;
  readonly photoUrl: string;
}

/** Тело POST /api/Businesses */
export interface CreateBusinessRequest {
  readonly name: string;
  readonly ownerId: string;
  readonly description: string;
  readonly location: BusinessLocationDto;
}

/** Ответ POST /api/Businesses */
export interface CreatedBusinessDto {
  readonly id: string;
  readonly ownerId: string;
  readonly name: string;
  readonly description: string;
  readonly location: BusinessLocationDto;
  readonly status: string;
  readonly createdAt: string;
  readonly updatedAt: string | null;
}

export type PublicBusinessEmployeeDto = PublicEmployeeDto;

export type BusinessServiceCatalogItemDto = BusinessServiceItemDto;

/** Склеенные данные страницы салона (3 запроса). */
export interface SalonDetailsDto extends BusinessDetailsDto {
  readonly id: string;
  readonly services: readonly BusinessServiceItemDto[];
  readonly employees: readonly BusinessEmployeeDto[];
}
