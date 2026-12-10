export interface AvailableSlotDto {
  readonly start: string;
  readonly end: string;
}

export interface BusinessBookingDto {
  readonly bookingId: string;
  readonly businessId: string;
  readonly staffId: string;
  readonly serviceId: string;
  readonly clientId: string;
  readonly startTime: string;
  readonly endTime: string;
  readonly price: number;
  readonly currency: string | null;
  readonly status: 'Confirmed' | 'Cancelled' | 'Pending' | 'Completed';
}

export interface CreateBookingRequest {
  readonly businessId: string;
  // TODO: Remove staffId once the backend supports owner bookings without an employee.
  readonly staffId: string;
  readonly serviceId: string;
  readonly startTime: string;
  readonly endTime: string;
}
