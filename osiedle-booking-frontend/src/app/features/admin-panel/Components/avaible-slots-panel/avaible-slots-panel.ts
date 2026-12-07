import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { HttpErrorResponse } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';
import {
  forkJoin,
  Subject,
  catchError,
  distinctUntilChanged,
  map,
  of,
  switchMap,
  throwError,
} from 'rxjs';
import {
  BusinessServiceCatalogItemDto,
  PublicBusinessEmployeeDto,
} from '../../../../core/models/business.dto';
import { AvailableSlotDto } from '../../../../core/models/booking.dto';
import { BookingsService } from '../../../../core/services/bookings.service';
import { BusinessesService } from '../../../../core/services/businesses.service';

const SOLO_SEEDED_BUSINESS_ID = '20000000-0000-0000-0000-000000000003';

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
  private readonly today = this.startOfDay(new Date());
  private weekStart = this.startOfWeek(this.today);
  selectedDate = new Date(this.today);
  readonly hours = Array.from({ length: 10 }, (_, index) => index + 9);
  employees: readonly PublicBusinessEmployeeDto[] = [];
  services: readonly BusinessServiceCatalogItemDto[] = [];
  selectedServiceId = '';
  availableSlots: readonly AvailableSlotDto[] = [];
  isLoadingCatalog = false;
  isLoadingSlots = false;
  errorMessage = '';

  constructor() {
    this.availabilityRequests
      .pipe(
        switchMap(() => {
          const service = this.selectedService;
          if (!service) {
            return of({ slots: [] as readonly AvailableSlotDto[], errorMessage: '' });
          }

          this.isLoadingSlots = true;
          this.errorMessage = '';
          return this.bookingsService
            .getAvailableSlots(service.employeeId, service.bookableServiceId, this.selectedDayKey)
            .pipe(
              map((slots) => ({ slots, errorMessage: '' })),
              catchError((error: unknown) =>
                of({
                  slots: [] as readonly AvailableSlotDto[],
                  errorMessage: this.getErrorMessage(error),
                }),
              ),
            );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe(({ slots, errorMessage }) => {
        this.availableSlots = slots;
        this.errorMessage = errorMessage;
        this.isLoadingSlots = false;
      });
  }

  ngOnInit(): void {
    this.route.queryParamMap
      .pipe(
        map((params) => params.get('businessId') ?? SOLO_SEEDED_BUSINESS_ID),
        distinctUntilChanged(),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((businessId) => this.loadBusiness(businessId));
  }

  private loadBusiness(businessId: string | null): void {
    this.services = [];
    this.employees = [];
    this.availableSlots = [];
    this.selectedServiceId = '';
    this.errorMessage = '';

    if (!businessId) {
      this.errorMessage = 'Укажите businessId самозанятого бизнеса в адресе календаря.';
      return;
    }

    this.isLoadingCatalog = true;
    forkJoin({
      employees: this.businessesService.getPublicEmployees(businessId).pipe(
        catchError((error: unknown) => {
          if (error instanceof HttpErrorResponse && error.error?.code === 'Employee.NotFound') {
            return of([] as readonly PublicBusinessEmployeeDto[]);
          }
          return throwError(() => error);
        }),
      ),
      services: this.businessesService.getBusinessServices(businessId),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ employees, services }) => {
          this.employees = employees;
          this.services = services;
          this.selectedServiceId = services[0]?.bookableServiceId ?? '';
          this.isLoadingCatalog = false;
          this.loadAvailableSlots();
        },
        error: (error: unknown) => {
          this.isLoadingCatalog = false;
          this.errorMessage = this.getErrorMessage(error);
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

  get selectedEmployee(): PublicBusinessEmployeeDto | undefined {
    const employeeId = this.selectedService?.employeeId;
    return this.employees.find((employee) => employee.id === employeeId);
  }

  get employeeLabel(): string {
    const employee = this.selectedEmployee;
    return employee ? `${employee.firstName} ${employee.lastName}` : 'Właściciel salonu';
  }

  get slotViews(): AvailableSlotView[] {
    return this.availableSlots.map((slot) => ({
      id: slot.start,
      time: this.timePart(slot.start),
      duration: this.durationMinutes(slot.start, slot.end),
    }));
  }

  showToday(): void {
    this.weekStart = this.startOfWeek(this.today);
    this.selectedDate = new Date(this.today);
    this.loadAvailableSlots();
  }

  changeWeek(offset: number): void {
    this.weekStart = this.addDays(this.weekStart, offset * 7);
    this.selectedDate = new Date(this.weekStart);
    this.loadAvailableSlots();
  }

  selectDay(day: CalendarDay): void {
    this.selectedDate = new Date(day.date);
    this.loadAvailableSlots();
  }

  onServiceChange(event: Event): void {
    const target = event.target;
    if (target instanceof HTMLSelectElement) {
      this.selectedServiceId = target.value;
      this.loadAvailableSlots();
    }
  }

  slotTop(slot: AvailableSlotView): number {
    const [hours, minutes] = slot.time.split(':').map(Number);
    return (hours - 9) * 64 + (minutes / 60) * 64;
  }

  private loadAvailableSlots(): void {
    if (this.selectedService) {
      this.availabilityRequests.next();
    }
  }

  private timePart(dateTime: string): string {
    return dateTime.split('T')[1]?.slice(0, 5) ?? '';
  }

  private durationMinutes(start: string, end: string): number {
    return (new Date(end).getTime() - new Date(start).getTime()) / 60_000;
  }

  private getErrorMessage(error: unknown): string {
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
