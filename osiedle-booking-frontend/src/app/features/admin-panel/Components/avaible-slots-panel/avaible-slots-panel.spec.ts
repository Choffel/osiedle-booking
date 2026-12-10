import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { ActivatedRoute, convertToParamMap } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';
import { BookingsService } from '../../../../core/services/bookings.service';
import { BusinessesService } from '../../../../core/services/businesses.service';
import { AvaibleSlotsPanel } from './avaible-slots-panel';

describe('AvaibleSlotsPanel', () => {
  let component: AvaibleSlotsPanel;
  let fixture: ComponentFixture<AvaibleSlotsPanel>;
  const getAvailableSlots = vi.fn((_employeeId: string, _serviceId: string, _date: string) =>
    of([{ start: '2026-12-06T09:00:00', end: '2026-12-06T10:00:00' }]),
  );
  const getBusinessBookings = vi.fn((_businessId: string, startDay: string, _endDay: string) =>
    of([
      {
        bookingId: 'booking-1',
        businessId: '20000000-0000-0000-0000-000000000003',
        staffId: '40000000-0000-0000-0000-000000000004',
        serviceId: '50000000-0000-0000-0000-000000000004',
        clientId: 'client-1',
        startTime: `${startDay}T10:00:00`,
        endTime: `${startDay}T11:00:00`,
        price: 120,
        currency: 'PLN',
        status: 'Confirmed' as const,
      },
    ]),
  );
  const businessesServiceStub = {
    getPublicEmployees: vi.fn(() =>
      throwError(
        () =>
          new HttpErrorResponse({
            status: 404,
            error: { code: 'Employee.NotFound', detail: 'Employee was not found' },
          }),
      ),
    ),
    getBusinessServices: vi.fn(() =>
      of([
        {
          bookableServiceId: '50000000-0000-0000-0000-000000000004',
          employeeId: '40000000-0000-0000-0000-000000000004',
          serviceName: 'Konsultacja i stylizacja',
          price: 100,
          duration: '01:00:00',
        },
      ]),
    ),
  };
  const bookingsServiceStub = {
    getAvailableSlots,
    getBusinessBookings,
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AvaibleSlotsPanel],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        {
          provide: ActivatedRoute,
          useValue: { queryParamMap: of(convertToParamMap({})) },
        },
        { provide: BusinessesService, useValue: businessesServiceStub },
        { provide: BookingsService, useValue: bookingsServiceStub },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(AvaibleSlotsPanel);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should render availability and seeded bookings from the API', async () => {
    (fixture.nativeElement.querySelector('.day-tab') as HTMLButtonElement).click();
    await fixture.whenStable();
    fixture.detectChanges();
    const panel = fixture.nativeElement as HTMLElement;

    expect(component.bookings).toHaveLength(1);
    expect(component.bookingsForSelectedDay).toHaveLength(1);
    expect(panel.querySelectorAll('.day-tab')).toHaveLength(7);
    expect(panel.querySelector('.day-tab[aria-pressed="true"]')).not.toBeNull();
    expect(panel.querySelectorAll('.hour-label')).toHaveLength(10);
    expect(panel.textContent).toContain('9:00');
    expect(panel.textContent).toContain('18:00');
    expect(panel.textContent).toContain('Wolny termin');
    expect(panel.textContent).toContain('Rezerwacja');
    expect(panel.textContent).toContain('Konsultacja i stylizacja');
    expect(panel.textContent).toContain('Właściciel salonu');
    expect(component.errorMessage).toBe('');
    expect(businessesServiceStub.getPublicEmployees).not.toHaveBeenCalled();
    expect(businessesServiceStub.getBusinessServices).toHaveBeenCalledWith(
      '20000000-0000-0000-0000-000000000003',
    );
    expect(getBusinessBookings).toHaveBeenCalledWith(
      '20000000-0000-0000-0000-000000000003',
      expect.any(String),
      expect.any(String),
    );
  });

  it('should change the selected date and week using the controls', () => {
    const previousLabel = component.weekDateLabel;
    const tuesdayTab = fixture.nativeElement.querySelectorAll('.day-tab')[1] as HTMLButtonElement;
    tuesdayTab.click();
    fixture.detectChanges();

    expect(component.weekDateLabel).not.toBe(previousLabel);
    expect(
      fixture.nativeElement.querySelector('.day-tab[aria-pressed="true"]')?.textContent,
    ).toContain('Wt');
    expect(getAvailableSlots).toHaveBeenLastCalledWith(
      '40000000-0000-0000-0000-000000000004',
      '50000000-0000-0000-0000-000000000004',
      component.selectedDayKey,
    );
    expect(getBusinessBookings).toHaveBeenLastCalledWith(
      '20000000-0000-0000-0000-000000000003',
      expect.any(String),
      expect.any(String),
    );

    const nextWeekButton = fixture.nativeElement.querySelector(
      '[aria-label="Następny tydzień"]',
    ) as HTMLButtonElement;
    nextWeekButton.click();
    fixture.detectChanges();

    expect(component.weekDateLabel).not.toBe(previousLabel);
    expect(
      fixture.nativeElement.querySelector('.day-tab[aria-pressed="true"]')?.textContent,
    ).toContain('Pn');
  });

  it('should return to the current week with the today button', () => {
    component.changeWeek(1);
    fixture.detectChanges();

    fixture.nativeElement.querySelector('.today-button').click();
    fixture.detectChanges();

    const expectedDate = new Date();
    expectedDate.setHours(0, 0, 0, 0);
    expect(component.selectedDate.toDateString()).toBe(expectedDate.toDateString());
  });
});
