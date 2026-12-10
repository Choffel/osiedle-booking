import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { HttpErrorResponse } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';
import {
  TimeoutError,
  Subject,
  catchError,
  distinctUntilChanged,
  finalize,
  map,
  of,
  switchMap,
  timeout,
} from 'rxjs';
import { BusinessServiceCatalogItemDto } from '../../../../core/models/business.dto';
import { AvailableSlotDto, BusinessBookingDto } from '../../../../core/models/booking.dto';
import { BookingsService } from '../../../../core/services/bookings.service';
import { BusinessesService } from '../../../../core/services/businesses.service';

const SEEDED_BUSINESS_ID = '20000000-0000-0000-0000-000000000003';

interface CalendarDay {
  date: Date;
  key: string;
  dayNumber: number;
  shortWeekday: string;
}

interface AvailableSlotView {
  id: string;
  time: string;
  duration: number;
}

@Component({
  selector: 'app-avaible-slots-panel',
  styleUrl: './avaible-slots-panel.scss',
  templateUrl: './avaible-slots-panel.html',
})
export class AvaibleSlotsPanel implements OnInit {
  private readonly destroyRef = inject(DestroyRef);
  private readonly bookingsService = inject(BookingsService);
  private readonly businessesService = inject(BusinessesService);
  private readonly route = inject(ActivatedRoute);
  private readonly availabilityRequests = new Subject<void>();
  private readonly bookingRequests = new Subject<void>();
  private readonly today = this.startOfDay(new Date());
  private weekStart = this.startOfWeek(this.today);
  private businessId = '';
  selectedDate = new Date(this.today);
  readonly hours = Array.from({ length: 10 }, (_, index) => index + 9);
  services: readonly BusinessServiceCatalogItemDto[] = [];
  selectedServiceId = '';
  availableSlots: readonly AvailableSlotDto[] = [];
  bookings: readonly BusinessBookingDto[] = [];
  isLoadingCatalog = false;
  isLoadingSlots = false;
  isLoadingBookings = false;
  private availabilityErrorMessage = '';
  private bookingsErrorMessage = '';

  constructor() {
    this.availabilityRequests
      .pipe(
        switchMap(() => {
          const service = this.selectedService;
          if (!service) {
            return of({ slots: [] as readonly AvailableSlotDto[], errorMessage: '' });
          }

          this.isLoadingSlots = true;
          this.availabilityErrorMessage = '';
          return this.bookingsService
            .getAvailableSlots(service.employeeId, service.bookableServiceId, this.selectedDayKey)
            .pipe(
              timeout({ first: 10_000 }),
              map((slots) => ({ slots, errorMessage: '' })),
              catchError((error: unknown) =>
                of({
                  slots: [] as readonly AvailableSlotDto[],
                  errorMessage: this.getErrorMessage(error),
                }),
              ),
              finalize(() => {
                this.isLoadingSlots = false;
              }),
            );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe(({ slots, errorMessage }) => {
        this.availableSlots = slots;
        this.availabilityErrorMessage = errorMessage;
        this.isLoadingSlots = false;
      });

    this.bookingRequests
      .pipe(
        switchMap(() => {
          this.isLoadingBookings = true;
          this.bookingsErrorMessage = '';
          return this.bookingsService
            .getBusinessBookings(
              this.businessId,
              this.dateKey(this.weekStart),
              this.dateKey(this.addDays(this.weekStart, 6)),
            )
            .pipe(
              timeout({ first: 10_000 }),
              map((bookings) => ({ bookings, errorMessage: '' })),
              catchError((error: unknown) =>
                of({
                  bookings: [] as readonly BusinessBookingDto[],
                  errorMessage: this.getErrorMessage(error),
                }),
              ),
              finalize(() => {
                this.isLoadingBookings = false;
              }),
            );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe(({ bookings, errorMessage }) => {
        this.bookings = bookings;
        this.bookingsErrorMessage = errorMessage;
        this.isLoadingBookings = false;
      });
  }

  ngOnInit(): void {
    this.route.queryParamMap
      .pipe(
        map((params) => params.get('businessId') ?? SEEDED_BUSINESS_ID),
        distinctUntilChanged(),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((businessId) => this.loadBusiness(businessId));
  }

  private loadBusiness(businessId: string | null): void {
    this.services = [];
    this.availableSlots = [];
    this.bookings = [];
    this.selectedServiceId = '';
    this.availabilityErrorMessage = '';
    this.bookingsErrorMessage = '';

    if (!businessId) {
      this.availabilityErrorMessage = 'Укажите businessId в адресе календаря.';
      return;
    }

    this.businessId = businessId;
    this.isLoadingCatalog = true;
    this.bookingRequests.next();
    this.businessesService
      .getBusinessServices(businessId)
      .pipe(
        timeout({ first: 10_000 }),
        takeUntilDestroyed(this.destroyRef),
        finalize(() => {
          this.isLoadingCatalog = false;
        }),
      )
      .subscribe({
        next: (services) => {
          this.services = services;
          this.selectedServiceId = services[0]?.bookableServiceId ?? '';
          this.isLoadingCatalog = false;
          this.loadAvailability();
        },
        error: (error: unknown) => {
          this.isLoadingCatalog = false;
          this.availabilityErrorMessage = this.getErrorMessage(error);
        },
      });
  }

  get weekDays(): CalendarDay[] {
    const weekdayLabels = ['Pn', 'Wt', 'Śr', 'Cz', 'Pt', 'Sb', 'Nd'];

    return weekdayLabels.map((shortWeekday, index) => {
      const date = this.addDays(this.weekStart, index);
      return {
        date,
        key: this.dateKey(date),
        dayNumber: date.getDate(),
        shortWeekday,
      };
    });
  }

  get weekDateLabel(): string {
    const label = this.selectedDate.toLocaleDateString('pl-PL', {
      weekday: 'long',
      day: 'numeric',
      month: 'long',
    });
    return `${label.charAt(0).toUpperCase()}${label.slice(1)}`;
  }

  get selectedDayKey(): string {
    return this.dateKey(this.selectedDate);
  }

  get selectedService(): BusinessServiceCatalogItemDto | undefined {
    return this.services.find((service) => service.bookableServiceId === this.selectedServiceId);
  }

  get employeeLabel(): string {
    return 'Właściciel salonu';
  }

  get errorMessage(): string {
    return this.availabilityErrorMessage || this.bookingsErrorMessage;
  }

  get slotViews(): AvailableSlotView[] {
    return this.availableSlots.map((slot) => ({
      id: slot.start,
      time: this.timePart(slot.start),
      duration: this.durationMinutes(slot.start, slot.end),
    }));
  }

  get bookingsForSelectedDay(): readonly BusinessBookingDto[] {
    return this.bookings.filter((booking) => this.isBookingForSelectedDay(booking));
  }

  private isBookingForSelectedDay(booking: BusinessBookingDto): boolean {
    const selectedEmployeeId = this.selectedService?.employeeId;
    return (
      Boolean(selectedEmployeeId) &&
      booking.status !== 'Cancelled' &&
      booking.staffId === selectedEmployeeId &&
      this.dateKey(new Date(booking.startTime)) === this.selectedDayKey
    );
  }

  showToday(): void {
    this.weekStart = this.startOfWeek(this.today);
    this.selectedDate = new Date(this.today);
    this.loadCalendarData();
  }

  changeWeek(offset: number): void {
    this.weekStart = this.addDays(this.weekStart, offset * 7);
    this.selectedDate = new Date(this.weekStart);
    this.loadCalendarData();
  }

  selectDay(day: CalendarDay): void {
    this.selectedDate = new Date(day.date);
    this.loadCalendarData();
  }

  onServiceChange(event: Event): void {
    const target = event.target;
    if (target instanceof HTMLSelectElement) {
      this.selectedServiceId = target.value;
      this.loadCalendarData();
    }
  }

  slotTop(slot: AvailableSlotView): number {
    const [hours, minutes] = slot.time.split(':').map(Number);
    return (hours - 9) * 64 + (minutes / 60) * 64;
  }

  bookingTop(booking: BusinessBookingDto): number {
    return this.slotTop({
      id: booking.bookingId,
      time: this.timePart(booking.startTime),
      duration: this.durationMinutes(booking.startTime, booking.endTime),
    });
  }

  bookingHeight(booking: BusinessBookingDto): number {
    return (this.durationMinutes(booking.startTime, booking.endTime) * 64) / 60 - 6;
  }

  bookingServiceName(booking: BusinessBookingDto): string {
    return (
      this.services.find((service) => service.bookableServiceId === booking.serviceId)
        ?.serviceName ?? 'Usługa'
    );
  }

  private loadCalendarData(): void {
    this.loadAvailability();
    if (this.businessId) {
      this.bookingRequests.next();
    }
  }

  private loadAvailability(): void {
    if (this.selectedService) {
      this.availabilityRequests.next();
    }
  }

  timePart(dateTime: string): string {
    return new Date(dateTime).toLocaleTimeString('pl-PL', {
      hour: '2-digit',
      minute: '2-digit',
      hour12: false,
    });
  }

  private durationMinutes(start: string, end: string): number {
    return (new Date(end).getTime() - new Date(start).getTime()) / 60_000;
  }

  private getErrorMessage(error: unknown): string {
    if (error instanceof TimeoutError) {
      return 'Сервер долго не отвечает. Проверьте, что локальный backend запущен на порту 8080.';
    }

    if (error instanceof HttpErrorResponse) {
      if (error.error?.code === 'Employee.NotFound') {
        return 'Dla właściciela nie skonfigurowano godzin pracy w wybranym dniu.';
      }
      if (error.error?.code === 'BookableService.NotFound') {
        return 'W tym biznesie nie skonfigurowano jeszcze żadnej usługi.';
      }
      const detail = error.error?.detail;
      if (typeof detail === 'string' && detail.trim()) {
        return detail;
      }
      return `Nie udało się pobrać danych kalendarza (HTTP ${error.status}).`;
    }
    return 'Nie udało się pobrać danych kalendarza.';
  }

  private startOfWeek(date: Date): Date {
    const monday = this.startOfDay(date);
    monday.setDate(monday.getDate() - ((monday.getDay() + 6) % 7));
    return monday;
  }

  private addDays(date: Date, count: number): Date {
    const result = new Date(date);
    result.setDate(result.getDate() + count);
    return result;
  }

  private dateKey(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  }

  private startOfDay(date: Date): Date {
    return new Date(date.getFullYear(), date.getMonth(), date.getDate());
  }
}
